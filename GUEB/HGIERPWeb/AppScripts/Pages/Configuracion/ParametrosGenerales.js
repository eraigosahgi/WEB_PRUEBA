var Agregar = false;
var Editar = false;
var Eliminar = false;

var Correos_Storage = [];
AlmacenCorreos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Correos_Storage
});

var PlantillasCorreo_Storage = [], Tipos_Planilla_Correos = [], Tipos_Correo = [];
AlmacenPlantillasCorreo = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: PlantillasCorreo_Storage
});

var GrupoValidarParametrosGenerales = "GrupoValidarParametrosGenerales";
var opcion_permiso = 2310532, funcion_formulario = "Consultar";

var modo_contable;

app.controller('ParametrosGeneralesController', function ParametrosGeneralesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvParametrosGenerales, SrvFormatosNet, SrvCorreos, SrvConceptosNom, SrvPlantillasCorreo, SrvDatosFijos, SrvUsuarios, SrvCalendario) {

    ValidarPuntoDeVenta = "GrupoValidarParametrosGenerales";
    $("#summary_ParametrosGenerales").dxValidationSummary({
        validationGroup: GrupoValidarParametrosGenerales
    });

    $("#tabs_parametros_Admin").addClass("active");
    $("#tabs_parametros_Admin").click();

    $("#tabs_parametros_Contable").hide();
    $("#tabs_parametros_Contable").removeClass("active");

    $("#tabs_parametros_Nomina").hide();
    $("#tabs_parametros_Nomina").removeClass("active");

    $("#tabs_parametros_Pos").hide();
    $("#tabs_parametros_Pos").removeClass("active");

    $("#tabs_parametros_Params").hide();
    $("#tabs_parametros_Params").removeClass("active");


    //Campos Pestaña General
    var Datos_IntModoGral,
        Datos_StrFormatoIValor,
        Datos_StrFormatoICantidad,
        Datos_StrFormatoIPrecio,
        Datos_LogoEnInformes,
        Datos_IntPlantillaDefault,
        Datos_IntMargenSup,
        Datos_IntMargenInf,
        Datos_IntMargenIzq,
        Datos_IntMargenDer,
        Datos_IntConcatenaNombreTercero,
        Datos_IntSeguridadEnCampos,
        Datos_BitConsultaInactivos,
        Datos_BitAgrupaSeccion,
        Datos_IntPermiteDatoCero,
        Datos_IntPermiteDatoCeroTbl,
        Datos_BitMaximizaConsulta,
        Datos_IntProcesosAdm,
        Datos_IntImagenes,
        Datos_bitEliminaAuditoria,
        Datos_intMesesEliminacionAu,
        Datos_IntTiempoTareas,
        Datos_IntDiasCopia,
        Datos_IntGridAltoTit,
        Datos_IntGridAltoFila,
        Datos_IntGridAltoAnchar;
    //Datos_PhFacturaxInmueble,
    //Datos_IntPhTerceroAux,
    //Datos_IntPhTiempoAsamblea,
    //Datos_IntSepararIntereses,
    //Datos_IntFacturaxIva,
    //Datos_IntIncentivoModo,
    //Datos_IntIncentivoPorDia,
    //Datos_IntIncentivoPorFestivo,
    //Datos_IntOperacionIncentivo,
    //Datos_TblIncentivoProducto,
    //Datos_IntDecimalesVotos,
    //Datos_IntPh,
    //Datos_IntDecimalesEnsamble,
    //Datos_IntInformacionXempresa;



    //Campos Pestaña Parametros
    var Datos_StrTerceroDato0,
        Datos_StrTerceroDato1,
        Datos_StrTerceroDato2,
        Datos_StrTerceroDato3,
        Datos_StrTerceroDato4,
        Datos_StrTerceroDato5,
        Datos_StrTerceroDato6,
        Datos_StrTerceroDato7,
        Datos_StrTerceroDatoN1,
        Datos_StrTerceroDatoN2,
        Datos_IntTerceroAnchoDato0,
        Datos_IntTerceroAnchoDato1,
        Datos_IntTerceroAnchoDato2,
        Datos_IntTerceroAnchoDato3,
        Datos_IntTerceroAnchoDato4,
        Datos_IntTerceroAnchoDato5,
        Datos_IntTerceroAnchoDato6,
        Datos_IntTerceroAnchoDato7,
        Datos_IntTerceroAnchoDatoN1,
        Datos_IntTerceroAnchoDatoN2,
        Datos_StrNombreContactoTecnico1,
        Datos_StrNombreContactoTecnico2,
        Datos_StrNombreContactoTecnico3,
        Datos_StrNombreContactoTecnico4,
        Datos_StrNombreContactoTecnico5,
        Datos_StrTerceroParametro1,
        Datos_StrTerceroParametro2,
        Datos_StrTerceroParametro3,
        Datos_StrTerceroParametro4,
        Datos_StrTerceroParametro5,
        Datos_BitTerceroConsultaDato1,
        Datos_IntMaestrosMemoria,
        Datos_StrParam1Producto,
        Datos_StrParam2Producto,
        Datos_StrParam3Producto,
        Datos_StrParam4Producto,
        Datos_StrParam5Producto,
        Datos_StrParam6Producto,
        Datos_StrParam7Producto,
        Datos_StrParam8Producto,
        Datos_StrParam9Producto,
        Datos_IntParam1ProductoAncho,
        Datos_IntParam2ProductoAncho,
        Datos_IntParam3ProductoAncho,
        Datos_IntParam4ProductoAncho,
        Datos_IntParam5ProductoAncho,
        Datos_IntParam5ProductoAncho,
        Datos_IntParam6ProductoAncho,
        Datos_IntParam7ProductoAncho,
        Datos_IntParam8ProductoAncho,
        Datos_IntParam9ProductoAncho,
        Datos_StrProductoParametro1,
        Datos_StrProductoParametro2,
        Datos_StrProductoParametro3,
        Datos_StrProductoParametro4,
        Datos_StrProductoParametro5,
        Datos_StrProductoParametro6,
        Datos_BitProductoConsultaCodAlt,
        Datos_IntLabel1Doc,
        Datos_IntLabel2Doc,
        Datos_IntLabel3Doc,
        Datos_StrDocParametro1,
        Datos_IntF4ListasDePrecio,
        Datos_StrF4Dato1,
        Datos_StrF4Dato2,
        Datos_IntF4TodasListas,
        Datos_StrF8Dato1,
        Datos_StrF8Dato2,
        Datos_IntF8SoloBodega,
        Datos_IntF6TodasListas,
        Datos_IntF6ProdutosSinSaldo;

    //Campos Pestaña Administrativo
    var Datos_StrFormatoValor,
        Datos_StrFormatoValorD,
        Datos_StrFormatoPrecio,
        Datos_StrFormatoCantidad,
        Datos_StrFormatoPorcentaje,
        Datos_IntDecimalesAdm,
        Datos_IntDecimalesAdmD,
        Datos_IntDecimalesPrecio,
        Datos_IntDecimalesCan,
        Datos_IntDecimalesPorcentaje,
        Datos_IntCasoValidaContrato,
        Datos_IntCalculaCartera,
        Datos_IntFormaCarteraCXP,
        Datos_IntControlDiasCartera,
        Datos_IntDiasBloqueoCartera,
        Datos_StrCrmParametro1,
        Datos_StrCrmParametro2,
        Datos_IntMostrarTransDoc,
        Datos_IntMostrarFecVen,
        Datos_IntModFechas,
        Datos_IntFecha1,
        Datos_IntFecha2,
        Datos_IntFecha3,
        Datos_IntFecha4,
        Datos_StrDesFecha1,
        Datos_StrDesFecha2,
        Datos_StrDesFecha3,
        Datos_StrDesFecha4,
        Datos_StrCrmParametro4,
        Datos_StrCrmParametro3,
        Datos_IntColorEstado;

    //Campos Pestaña Administrativo Happgi Plus
    var Datos_KardexPorDefecto,
        Datos_IntPrimeroEntradas,
        Datos_IntManejaFactor,
        Datos_IntSaldos,
        Datos_IntValidaCosteoSalidas,
        Datos_IntCostoSaldoNegativo,
        Datos_IntInvUbicacion,
        Datos_IntValuacionInventario,
        Datos_IntKardexAut,
        Datos_IntIncluyeDescuento,
        Datos_IntPorDivision,
        Datos_IntUtilidadVenta,
        Datos_IntActualizaPrecio1,
        Datos_IntActualizacionAutomatica,
        Datos_IntRedondear,
        Datos_StrCampo1,
        Datos_StrCampo2,

        //Nuevos campos edicion >1
        Datos_IntInvLote,
        Datos_IntInvTalla,
        Datos_IntInvColor,
        Datos_StrNombreLote,
        Datos_StrInvDesTalla,
        Datos_StrInvDesColor,
        Datos_IntDescLista,
        Datos_StrDescSerie,
        Datos_StrDescSerie1,
        Datos_StrDescSerie2,
        Datos_StrDescSerie3,
        Datos_StrIvaGeneral,
        Datos_IntFechaLote,
        Datos_IntUbicacionLote,
        Datos_IntUltUbicacionLote,
        Datos_IntUsuarioLote,
        Datos_IntPesoLote,
        Datos_IntCostoLote,
        Datos_IntFactorLote,
        Datos_IntFormatoTerceroPuntos,
        Datos_IntCostoBodega;




    //Campos Pestaña Contable
    var Datos_IntInterfazLinea,
        Datos_IntConCuadra,
        Datos_IntDescuadreInterfaz,
        Datos_IntDecimalesCon,
        Datos_StrFormatoValorContable,
        Datos_IntFormatoDocumentoCon;


    //Campos Pestaña Nómina/General/Conceptos
    var Datos_IntInTerValo,
        Datos_IntPeriodosNom,
        Datos_StrFormatoCantidadN,
        Datos_StrFormatoValorN,
        Datos_IntDecimalesNom,
        Datos_IntFormatoDocumentoNom,
        Datos_PG_TelefonoDef,
        Datos_PG_DireccionDef,
        Datos_PG_EmailFEDef,
        Datos_PGIntTerDireccionDef,
        Datos_PGIntTerMailDef,
        Datos_PGIntTerTelefonoDef,
        Datos_PGIntTerCodPostalDef,
        Datos_StrConceptoApoyoSostenimiento;

    //Campos Pestaña Pos
    var Datos_IntMostrarBanco,
        Datos_IntModificaFPago,
        Datos_IntCreaMaestroPV,
        Datos_IntTempxUsuario,
        Datos_BitAutoGuardarPos,
        Datos_StrPOSParametro1,
        Datos_StrPOSParametro2,
        Datos_IntFormatoRetiroPos,
        Datos_IntPBalanza,
        Datos_IntPBalanzaBs,
        Datos_IntPBalanzaBDatos,
        Datos_IntPBalanzaParidad,
        Datos_IntPBalanzaBParada;

    //Campos Pestaña Defecto
    var Datos_TblIvasDef;
    var Datos_TblFormasDePAgoDef = '';
    var Datos_TblActividadDef,
        Datos_TblCausasDef,
        Datos_TblDiagnosticosDef,
        Datos_TblTiposEventoDef,
        Datos_TblNivelEventoDef,
        Datos_TblEstadosDef,
        Datos_TblReferenciasDef,
        Datos_TblEstadosCierre,
        Datos_TblTercerosDef,
        Datos_IntTipoPersonaDef,
        Datos_IntRegimenDef;


    function SeleccionarItem(miArray, ID) {
        for (var i = 0; i < miArray.length; i += 1) {
            if (ID == miArray[i].Codigo) {
                return i;
            }
        }
    }

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoParametrosGenerales = function (edicion) {

        $scope.Edicion = edicion;
        ////Controlar Tab según la edición del aplicativo		
        //switch (edicion) {
        //    case -1: //Happgi Factura
        //        break;

        //    case 1://Happgi Plus
        //        setTimeout(function () {

        //            $('#TxtPrm_AdminGeneral_IntDecimalesPorcentaje').keydown(function (data) {
        //                if (data.keyCode == 13 || data.keyCode == 113) {
        //                    CambiarTab("Inventarios", $rootScope.Edicion);
        //                    setTimeout(function (e) {
        //                        $("#TxtParametrosGenerales_KardexPorDefecto").focus();
        //                    }, 100);

        //                }
        //            });

        //            $('#TxtPrm_Nomina_IntFormatoDocumentoNom').keydown(function (data) {
        //                if (data.keyCode == 13 || data.keyCode == 113) {
        //                    CambiarTab("Conceptos");
        //                    setTimeout(function (e) {
        //                        $("#TxtPrm_Nomina_StrConceptoBasico").focus();
        //                    }, 100);

        //                }
        //            });
        //        }, 500);
        //        break;
        //    case 3:

        //    default:
        //}


        //Funciones de Carga de maestros 
        //Cuadre
        //function CargarCuadre(index) {
        //    SrvDatosFijos.ConsultarOperaciones().then(function (data) {
        //        //Campo_Requerido_Cuadre("GrupoValidarTransaccionGestion");
        //        Actualiza_TabIndex_Cuadre(index);
        //    });
        //}

        switch (edicion) {
            case -1: //Happgi Factura
                //Administrativo
                if (sessionStorage.getItem("AplicacionCodigo") == 23) {
                    //$("#tabs_parametros_Admin").show();
                }
                //Contable
                if (sessionStorage.getItem("AplicacionCodigo") == 24) {
                    $("#tabs_parametros_Contable").show();
                }
                //Nomina
                if (sessionStorage.getItem("AplicacionCodigo") == 25) {
                    $("#tabs_parametros_Nomina").show();
                    $("#tabs_parametros_Defecto").hide();

                }
                break;

            case 1://Happgi Plus
                //Administrativo
                if (sessionStorage.getItem("AplicacionCodigo") == 23) {
                    //$("#tabs_parametros_Admin").show();
                }
                //Contable
                if (sessionStorage.getItem("AplicacionCodigo") == 24) {
                    $("#tabs_parametros_Contable").show();
                }
                //Nomina
                if (sessionStorage.getItem("AplicacionCodigo") == 25) {
                    $("#tabs_parametros_Nomina").show();
                    $("#tabs_parametros_Defecto").hide();
                }
                //Pos
                if (sessionStorage.getItem("AplicacionCodigo") == 26) {
                    $("#tabs_parametros_Pos").show();
                    $("#tabs_parametros_Params").show();
                }
                break;
            case 3:
                $("#tabs_parametros_Admin").show();
                $("#tabs_parametros_Contable").show();
                $("#tabs_parametros_Nomina").show();
                $("#tabs_parametros_Pos").show();
                $("#tabs_parametros_Params").show();

            default:
        }


    }

    ////Campos Pestaña Contable
    //// Formato de impresión
    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'ContableIntFormatoDocumentoCon',
    //    Titulo: 'Formato de impresión',
    //    urlapi: '/api/FormatosNet/ConsultarNew?codigo=*&tipo=4&valida_permiso=false',
    //    ValidarVacio: false,
    //    index: 1053236,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdFormato",
    //    Campo_Descripcion: "StrNombre",
    //    Nombre_Function: "TeclaEnterContableIntFormatoDocumentoCon();",
    //}).then(function (Datos) {
    //    $scope.TxtPrm_Contable_IntFormatoDocumentoCon = Datos;
    //    setTimeout(function () {
    //        Bloquear_ContableIntFormatoDocumentoCon();
    //    }, 1400);
    //});

    //Campos Pestaña Nómina
    // Formato planilla
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaIntFormatoDocumentoNom',
        Titulo: 'Formato planilla de pago',
        urlapi: '/api/FormatosNet/ConsultarNew?codigo=*&tipo=5&valida_permiso=false',
        ValidarVacio: false,
        index: 1053244,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdFormato",
        Campo_Descripcion: "StrNombre",
        Nombre_Function: "TeclaEnterNominaIntFormatoDocumentoNom();",
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_IntFormatoDocumentoNom = Datos;
        setTimeout(function () {
            Bloquear_NominaIntFormatoDocumentoNom();
        }, 1400);
    });

    // Básico
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoBasico',
        Titulo: 'Básico',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532407,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200001,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoBasico = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoBasico();
        }, 1400);
    });

    // Básico
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoBasicoTurno',
        Titulo: 'Básico',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532408,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200002,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoBasicoTurno = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoBasicoTurno();
        }, 1400);
    });

    // Horas OD
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasOD',
        Titulo: 'Horas OD',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532409,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200003,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasOD = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasOD();
        }, 1400);
    });

    // Horas ON
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasON',
        Titulo: 'Horas ON',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532410,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200004,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasON = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasON();
        }, 1400);
    });

    // Horas FD
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasFD',
        Titulo: 'Horas FD',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532411,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200005,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasFD = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasFD();
        }, 1400);
    });

    // Horas FN
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasFN',
        Titulo: 'Horas FN',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532412,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200006,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasFN = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasFN();
        }, 1400);
    });

    // Horas ED
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasED',
        Titulo: 'Horas ED',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532413,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200007,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasED = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasED();
        }, 1400);
    });

    // Horas EN
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasEN',
        Titulo: 'Horas EN',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532414,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200008,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasEN = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasEN();
        }, 1400);
    });

    // Horas EFD
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasEFD',
        Titulo: 'Horas EFD',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532415,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200009,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasEFD = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasEFD();
        }, 1400);
    });

    // Horas EFN
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrCHorasEFN',
        Titulo: 'Horas EFN',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532416,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200010,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrCHorasEFN = Datos;
        setTimeout(function () {
            Bloquear_NominaStrCHorasEFN();
        }, 1400);
    });

    // Cesantías
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoCesantias',
        Titulo: 'Cesantías',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532417,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200011,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoCesantias = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoCesantias();
        }, 1400);
    });

    // Int Cesantías
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoIntCesantias',
        Titulo: 'Int Cesantías',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532418,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200012,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoIntCesantias = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoIntCesantias();
        }, 1400);
    });

    // Prima
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoPrima',
        Titulo: 'Prima',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532419,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200013,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoPrima = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoPrima();
        }, 1400);
    });

    // Vacaciones
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoVacaciones',
        Titulo: 'Vacaciones',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532420,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200014,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoVacaciones = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoVacaciones();
        }, 1400);
    });

    // Vacaciones C.
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'NominaStrConceptoVacacionesCom',
        Titulo: 'Vacaciones C.',
        urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
        ValidarVacio: false,
        index: 10532421,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdConcepto",
        Campo_Descripcion: "StrDescripcion",
        //index: 231053200015,
    }).then(function (Datos) {
        $scope.TxtPrm_Nomina_StrConceptoVacacionesCom = Datos;
        setTimeout(function () {
            Bloquear_NominaStrConceptoVacacionesCom();
        }, 1400);
    });

    // Apoyo Sostenimiento
    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'NominaStrConceptoApoyoSostenimiento',
    //    Titulo: 'Apoyo Sostenimiento',
    //    urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
    //    ValidarVacio: false,
    //    index: 10532422,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdConcepto",
    //    Campo_Descripcion: "StrDescripcion",
    //    //index: 231053200016,
    //    Nombre_Function: "TeclaEnterNominaStrConceptoApoyoSostenimiento();",
    //}).then(function (Datos) {
    //    $scope.TxtPrm_Nomina_StrConceptoApoyoSostenimiento = Datos;
    //    setTimeout(function () {
    //        Bloquear_NominaStrConceptoApoyoSostenimiento();
    //    }, 1400);
    //});

    //Campos pestaña Defecto
    // Tipo de tercero
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Tipo de tercero',
        Nombre: 'PG_TipoTercero',
        urlapi: 'api/TiposTerceros/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328002,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdTipoTercero",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_TipoTercero = Datos;
        setTimeout(function () {
            Bloquear_PG_TipoTercero();
        }, 1000);
    });

    // Vendedor
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Vendedor',
        Nombre: 'PG_Vendedor',
        urlapi: 'api/Vendedores/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 105328012,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdVendedor",
        Campo_Descripcion: "StrNombre",
    }).then(function (Datos) {
        $scope.txtPG_Vendedor = Datos;
        setTimeout(function () {
            Bloquear_PG_Vendedor();
        }, 1000);
    });

    // Ciudad
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Ciudad',
        Nombre: 'PG_Ciudad',
        urlapi: 'api/Ciudades/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328013,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdCiudad",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Ciudad = Datos;
        setTimeout(function () {
            Bloquear_PG_Ciudad();
        }, 1000);
    });

    // Sector
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Sector',
        Nombre: 'PG_Sector',
        urlapi: 'api/Sectores/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328014,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdSector",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Sector = Datos;
        setTimeout(function () {
            Bloquear_PG_Sector();
        }, 1000);
    });

    // Barrio
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Barrio',
        Nombre: 'PG_Barrio',
        urlapi: 'api/Barrios/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328015,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdBarrio",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Barrio = Datos;
        setTimeout(function () {
            Bloquear_PG_Barrio();
        }, 1000);
    });

    // Entidad
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Entidad financiera',
        Nombre: 'PG_Entidad',
        urlapi: 'api/EntidadesFinancieras/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328016,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdEntidad",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Entidad = Datos;
        setTimeout(function () {
            Bloquear_PG_Entidad();
        }, 1000);
    });

    // Tipo de identificación
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Tipo de identificación',
        Nombre: 'PG_TipoIdDefecto',
        urlapi: 'api/DatosFijos/TipoIdentificacionNew/',
        ValidarVacio: true,
        index: 105328003,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
    }).then(function (Datos) {
        $scope.PG_TipoIdDefecto = Datos;
    });

    // Teléfono
    $("#PG_TelefonoDef").dxTextBox({
        label: "Teléfono",
        tabIndex: 105328004,
        name: "controlPG_TelefonoDef",
        onValueChanged: function (data) {
            Datos_PG_TelefonoDef = data.value;
        }
    });

    // Dirección
    $("#PG_DireccionDef").dxTextBox({
        label: "Dirección",
        tabIndex: 105328006,
        name: "controlPG_DireccionDef",
        onValueChanged: function (data) {
            Datos_PG_DireccionDef = data.value;
        }
    });

    // Sucursal
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Sucursal',
        Nombre: 'PG_Sucursal',
        urlapi: 'api/Sucursales/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 105328017,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdSucursal",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Sucursal = Datos;
        setTimeout(function () {
            Bloquear_PG_Sucursal();
        }, 1000);
    });

    // Centro de costo
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Centro de costo',
        Nombre: 'PG_CCosto',
        urlapi: 'api/CentrosCostos/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 105328018,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdCCosto",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_CCosto = Datos;
        setTimeout(function () {
            Bloquear_PG_CCosto();
        }, 1000);
    });

    // Subcentro de costo
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Subcentro de costo',
        Nombre: 'PG_SubCCosto',
        urlapi: 'api/SubCentrosCostos/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 105328019,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdSubCCosto",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_SubCCosto = Datos;
        setTimeout(function () {
            Bloquear_PG_SubCCosto();
        }, 1000);
    });

    // Línea
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Línea',
        Nombre: 'PG_Linea',
        urlapi: 'api/Lineas/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 105328020,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdLinea",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Lineas = Datos;
        setTimeout(function () {
            Bloquear_PG_Linea();
        }, 1000);
    });

    // Grupo
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Grupo',
        Nombre: 'PG_Grupo',
        urlapi: 'api/Grupos/Obtener?valida_permiso=false',
        ValidarVacio: true,
        index: 105328021,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdGrupo",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Grupo = Datos;
        setTimeout(function () {
            Bloquear_PG_Grupo();
        }, 1000)
    });

    // Unidad
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Unidad',
        Nombre: 'PG_Unidad',
        urlapi: 'api/Unidades/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 105328022,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdUnidad",
        Campo_Descripcion: "StrDescripcion",
    }).then(function (Datos) {
        $scope.txtPG_Unidad = Datos;
        setTimeout(function () {
            Bloquear_PG_Unidad();
        }, 1000)
    });

    // Tarifa IVA
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Tarifa IVA',
    //    Nombre: 'PG_Tarifa',
    //    urlapi: '/api/TarifasIva/ObtenerLista?true&valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 10532823,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdIva",
    //    Campo_Descripcion: "StrDescripcion",
    //    Nombre_Function: "TeclaEnterPG_Tarifa",
    //}).then(function (Datos) {
    //    $scope.txtPG_TarifaIva = Datos;
    //    setTimeout(function () {
    //        Bloquear_PG_Tarifa();
    //    }, 1000)
    //});

    //Códigos Postales DIAN
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Código postal',
        Nombre: 'PG_CodPostalDIANDef',
        urlapi: '/api/FEListasApi/ConsultarListaNew?codigo_lista=1',
        ValidarVacio: true,
        index: 105328008,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "CodigoItem",
        Campo_Descripcion: "CodigoItem",
    }).then(function (Datos) {
        $scope.txtPG_CodPostalDIANDef = Datos;
    });

    //Email Factura Electronica def
    $("#txtPG_EmailFE").dxTextBox({
        label: "Email Factura Electrónica",
        tabIndex: 105328010,
        name: "controlPG_EmailFEDef",
        onValueChanged: function (data) {
            Datos_PG_EmailFEDef = data.value;

            $('#txtPG_EmailFE').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarParametrosGenerales,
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
    }).dxValidator({
        validationGroup: GrupoValidarParametrosGenerales,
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




    //$("#TxtParametrosGenerales_Redondear").dxSelectBox({
    //    name: "TxtParametrosGenerales_Redondear",
    //    accessKey: "TxtParametrosGenerales_Redondear",
    //    dataSource: new DevExpress.data.ArrayStore({
    //        key: "Codigo",
    //        data: datos_redondear
    //    }),
    //    disabled: true,
    //    displayExpr: "Descripcion",
    //    valueExpr: "Codigo",
    //    tabIndex: 10532228,
    //    onValueChanged: function (data) {
    //        Datos_IntRedondear = data.value;

    //        function Redondear() {

    //            if (Datos_IntRedondear == 0) {

    //                Datos_IntRedondear = data.previousValue;

    //            } else {

    //                Datos_IntRedondear = data.value;

    //            }
    //        }

    //    }, onKeyDown: function (data) {
    //        if (data.event.key == "Enter") {
    //            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Redondear");
    //        }
    //    }

    //});

    // Obtener parámetros
    SrvParametrosGenerales.Obtener().then(function (data) {
        if (data.Datos != null) {
            CargarCampos(data);
        }

        function CargarCampos(data) {

            var datos = data.Datos;

            $rootScope.Edicion = data.Edicion;

            $rootScope.ValidaEdicionAplicativoParametrosGenerales($rootScope.Edicion);

            modo_contable = datos.IntModoGral;

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({
                items: datos_modo_contable,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                value: datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntModoGral = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntModoGral = datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo;

                    $('#TxtPrm_General_IntModoGral').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_General_IntModoGral");
                        }
                    });
                }
            });

            //Margenes
            $("#TxtParametrosGenerales_General_IntMargenSup").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntMargenSup",
                label: "**Superior**",
                accessKey: "TxtParametrosGenerales_General_IntMargenSup",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntMargenSup,
                onValueChanged: function (data) {
                    Datos_IntMargenSup = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMargenSup = datos.IntMargenSup;
                }
            });

            $("#TxtParametrosGenerales_General_IntMargenInf").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntMargenInf",
                label: "**Inferior**",
                accessKey: "TxtParametrosGenerales_General_IntMargenInf",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntMargenInf,
                onValueChanged: function (data) {
                    Datos_IntMargenInf = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMargenInf = datos.IntMargenInf;
                }
            });

            $("#TxtParametrosGenerales_General_IntMargenIzq").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntMargenIzq",
                label: "**Izquierda**",
                accessKey: "TxtParametrosGenerales_General_IntMargenIzq",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntMargenIzq,
                onValueChanged: function (data) {
                    Datos_IntMargenIzq = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMargenIzq = datos.IntMargenIzq;
                }
            });

            $("#TxtParametrosGenerales_General_IntMargenDer").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntMargenDer",
                label: "**Derecha**",
                accessKey: "TxtParametrosGenerales_General_IntMargenDer",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntMargenDer,
                onValueChanged: function (data) {
                    Datos_IntMargenDer = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMargenDer = datos.IntMargenDer;
                }
            });

            $("#TxtParametrosGenerales_General_BitAgrupaSeccion").dxCheckBox({
                text: '**Agrupa Sección**',
                value: datos.BitAgrupaSeccion,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_BitAgrupaSeccion = data.value;
                },
                onContentReady: function (data) {
                    Datos_BitAgrupaSeccion = datos.BitAgrupaSeccion;
                }
            });

            $("#TxtPrm_General_StrFormatoIValor").dxTextBox({
                label: "Valor",
                name: "TxtPrm_General_StrFormatoIValor",
                accessKey: "TxtPrm_General_StrFormatoIValor",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "40%",
                disabled: true,
                value: datos.StrFormatoIValor,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoIValor = "n0";

                    } else {
                        Datos_StrFormatoIValor = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoIValor = datos.StrFormatoIValor;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_General_StrFormatoIValor");
                    }
                }
            });

            $("#TxtPrm_General_StrFormatoICantidad").dxTextBox({
                label: "Cantidad",
                name: "TxtPrm_General_StrFormatoICantidad",
                accessKey: "TxtPrm_General_StrFormatoICantidad",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "40%",
                disabled: true,
                value: datos.StrFormatoICantidad,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoICantidad = "n0";

                    } else {
                        Datos_StrFormatoICantidad = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoICantidad = datos.StrFormatoICantidad;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_General_StrFormatoICantidad");
                    }
                }
            });

            $("#TxtPrm_General_StrFormatoIPrecio").dxTextBox({
                label: "Precio",
                name: "TxtPrm_General_StrFormatoIPrecio",
                accessKey: "TxtPrm_General_StrFormatoIPrecio",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "40%",
                disabled: true,
                value: datos.StrFormatoIPrecio,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoIPrecio = "n0";
                    } else {
                        Datos_StrFormatoIPrecio = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoIPrecio = datos.StrFormatoIPrecio;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_General_StrFormatoIPrecio");
                    }
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_LogoEnInformes").dxCheckBox({
                text: '**Logo en Informes**',
                value: datos.LogoEnInformes,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_LogoEnInformes = data.value;
                },
                onContentReady: function (data) {
                    Datos_LogoEnInformes = datos.LogoEnInformes;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntPlantillaDefault").dxCheckBox({
                text: '**Carga Plantilla Default**',
                value: datos.IntPlantillaDefault,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPlantillaDefault = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPlantillaDefault = datos.IntPlantillaDefault;
                }
            });

            //Campos Pestaña Parametros
            //Columna Terceros
            $("#TxtParametrosGenerales_Params_StrTerceroDato0").dxTextBox({
                label: "Dato 0",
                name: "TxtParametrosGenerales_Params_StrTerceroDato0",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato0",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato0,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato0 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato0 = datos.StrTerceroDato0;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato0");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato1").dxTextBox({
                label: "Dato 1",
                name: "TxtParametrosGenerales_Params_StrTerceroDato1",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato1",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato1,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato1 = datos.StrTerceroDato1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato2").dxTextBox({
                label: "Dato 2",
                name: "TxtParametrosGenerales_Params_StrTerceroDato2",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato2",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato2,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato2 = datos.StrTerceroDato2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato3").dxTextBox({
                label: "Dato 3",
                name: "TxtParametrosGenerales_Params_StrTerceroDato3",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato3",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato3,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato3 = datos.StrTerceroDato3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato3");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato4").dxTextBox({
                label: "Dato 4",
                name: "TxtParametrosGenerales_Params_StrTerceroDato4",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato4",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato4,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato4 = datos.StrTerceroDato4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato4");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato5").dxTextBox({
                label: "Dato 5",
                name: "TxtParametrosGenerales_Params_StrTerceroDato5",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato5",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato5,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato5 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato5 = datos.StrTerceroDato5;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato5");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato6").dxTextBox({
                label: "Dato 6",
                name: "TxtParametrosGenerales_Params_StrTerceroDato6",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato6",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato6,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato6 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato6 = datos.StrTerceroDato6;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato6");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDato7").dxTextBox({
                label: "Dato 7",
                name: "TxtParametrosGenerales_Params_StrTerceroDato7",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDato7",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDato7,
                onValueChanged: function (data) {
                    Datos_StrTerceroDato7 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDato7 = datos.StrTerceroDato7;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDato7");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato0").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato0",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato0",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato0,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato0 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato0 = datos.IntTerceroAnchoDato0;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato0");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato1").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato1",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato1",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato1,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato1 = datos.IntTerceroAnchoDato1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato2").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato2",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato2",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato2,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato2 = datos.IntTerceroAnchoDato2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato3").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato3",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato3",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato3,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato3 = datos.IntTerceroAnchoDato3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato3");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato4").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato4",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato4",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato4,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato4 = datos.IntTerceroAnchoDato4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato4");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato5").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato5",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato5",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato5,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato5 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato5 = datos.IntTerceroAnchoDato5;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato5");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato6").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato6",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato6",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato6,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato6 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato6 = datos.IntTerceroAnchoDato6;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato6");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato7").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDato7",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDato7",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDato7,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDato7 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDato7 = datos.IntTerceroAnchoDato7;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDato7");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDatoN1").dxTextBox({
                label: "Dato N1",
                name: "TxtParametrosGenerales_Params_StrTerceroDatoN1",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDatoN1",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDatoN1,
                onValueChanged: function (data) {
                    Datos_StrTerceroDatoN1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDatoN1 = datos.StrTerceroDatoN1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDatoN1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroDatoN2").dxTextBox({
                label: "Dato N2",
                name: "TxtParametrosGenerales_Params_StrTerceroDatoN2",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroDatoN2",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroDatoN2,
                onValueChanged: function (data) {
                    Datos_StrTerceroDatoN2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroDatoN2 = datos.StrTerceroDatoN2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroDatoN2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDatoN1,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDatoN1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDatoN1 = datos.IntTerceroAnchoDatoN1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2",
                accessKey: "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2",
                showSpinButtons: true,
                min: 0,
                disabled: true,
                value: datos.IntTerceroAnchoDatoN2,
                onValueChanged: function (data) {
                    Datos_IntTerceroAnchoDatoN2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTerceroAnchoDatoN2 = datos.IntTerceroAnchoDatoN2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico1").dxTextBox({
                label: "Dato 8",
                name: "TxtParametrosGenerales_Params_StrNombreContactoTecnico1",
                accessKey: "TxtParametrosGenerales_Params_StrNombreContactoTecnico1",
                mode: "text",
                disabled: true,
                value: datos.StrNombreContactoTecnico1,
                onValueChanged: function (data) {
                    Datos_StrNombreContactoTecnico1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreContactoTecnico1 = datos.StrNombreContactoTecnico1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrNombreContactoTecnico1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico2").dxTextBox({
                label: "Dato 9",
                name: "TxtParametrosGenerales_Params_StrNombreContactoTecnico2",
                accessKey: "TxtParametrosGenerales_Params_StrNombreContactoTecnico2",
                mode: "text",
                disabled: true,
                value: datos.StrNombreContactoTecnico2,
                onValueChanged: function (data) {
                    Datos_StrNombreContactoTecnico2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreContactoTecnico2 = datos.StrNombreContactoTecnico2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrNombreContactoTecnico2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico3").dxTextBox({
                label: "Dato 10",
                name: "TxtParametrosGenerales_Params_StrNombreContactoTecnico3",
                accessKey: "TxtParametrosGenerales_Params_StrNombreContactoTecnico3",
                mode: "text",
                disabled: true,
                value: datos.StrNombreContactoTecnico3,
                onValueChanged: function (data) {
                    Datos_StrNombreContactoTecnico3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreContactoTecnico3 = datos.StrNombreContactoTecnico3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrNombreContactoTecnico3");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico4").dxTextBox({
                label: "Dato 11",
                name: "TxtParametrosGenerales_Params_StrNombreContactoTecnico4",
                accessKey: "TxtParametrosGenerales_Params_StrNombreContactoTecnico4",
                mode: "text",
                disabled: true,
                value: datos.StrNombreContactoTecnico4,
                onValueChanged: function (data) {
                    Datos_StrNombreContactoTecnico4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreContactoTecnico4 = datos.StrNombreContactoTecnico4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrNombreContactoTecnico4");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico5").dxTextBox({
                label: "Dato 12",
                name: "TxtParametrosGenerales_Params_StrNombreContactoTecnico5",
                accessKey: "TxtParametrosGenerales_Params_StrNombreContactoTecnico5",
                mode: "text",
                disabled: true,
                value: datos.StrNombreContactoTecnico5,
                onValueChanged: function (data) {
                    Datos_StrNombreContactoTecnico5 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreContactoTecnico5 = datos.StrNombreContactoTecnico5;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrNombreContactoTecnico5");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroParametro1").dxTextBox({
                label: "Parámetro 1",
                name: "TxtParametrosGenerales_Params_StrTerceroParametro1",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroParametro1",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroParametro1,
                onValueChanged: function (data) {
                    Datos_StrTerceroParametro1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroParametro1 = datos.StrTerceroParametro1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroParametro1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroParametro2").dxTextBox({
                label: "Parámetro 2",
                name: "TxtParametrosGenerales_Params_StrTerceroParametro2",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroParametro2",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroParametro2,
                onValueChanged: function (data) {
                    Datos_StrTerceroParametro2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroParametro2 = datos.StrTerceroParametro2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroParametro2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroParametro3").dxTextBox({
                label: "Parámetro 3",
                name: "TxtParametrosGenerales_Params_StrTerceroParametro3",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroParametro3",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroParametro3,
                onValueChanged: function (data) {
                    Datos_StrTerceroParametro3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroParametro3 = datos.StrTerceroParametro3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroParametro3");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroParametro4").dxTextBox({
                label: "Parámetro 4",
                name: "TxtParametrosGenerales_Params_StrTerceroParametro4",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroParametro4",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroParametro4,
                onValueChanged: function (data) {
                    Datos_StrTerceroParametro4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroParametro4 = datos.StrTerceroParametro4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroParametro4");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrTerceroParametro5").dxTextBox({
                label: "Parámetro 5",
                tabIndex: 10532130,
                name: "TxtParametrosGenerales_Params_StrTerceroParametro5",
                accessKey: "TxtParametrosGenerales_Params_StrTerceroParametro5",
                mode: "text",
                disabled: true,
                value: datos.StrTerceroParametro5,
                onValueChanged: function (data) {
                    Datos_StrTerceroParametro5 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrTerceroParametro5 = datos.StrTerceroParametro5;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrTerceroParametro5");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_BitTerceroConsultaDato1").dxCheckBox({
                text: 'Consulta Dato1',
                value: datos.BitTerceroConsultaDato1,
                disabled: true,
                tabIndex: 10532131,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_BitTerceroConsultaDato1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_BitTerceroConsultaDato1 = datos.BitTerceroConsultaDato1;
                    $('#TxtParametrosGenerales_Params_BitTerceroConsultaDato1').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_BitTerceroConsultaDato1");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_IntMaestrosMemoria").dxCheckBox({
                text: 'Maestros en Memoria',
                value: datos.IntMaestrosMemoria,
                tabIndex: 10532132,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntMaestrosMemoria = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMaestrosMemoria = datos.IntMaestrosMemoria;
                    $('#TxtParametrosGenerales_Params_IntMaestrosMemoria').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntMaestrosMemoria");
                        }
                    });
                }
            });

            //Columna Productos
            $("#TxtParametrosGenerales_Params_StrParam1Producto").dxTextBox({
                label: "Dato 1",
                name: "TxtParametrosGenerales_Params_StrParam1Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam1Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam1Producto,
                onValueChanged: function (data) {
                    Datos_StrParam1Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam1Producto = datos.StrParam1Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam1Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam2Producto").dxTextBox({
                label: "Dato 2",
                name: "TxtParametrosGenerales_Params_StrParam2Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam2Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam2Producto,
                onValueChanged: function (data) {
                    Datos_StrParam2Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam2Producto = datos.StrParam2Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam2Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam3Producto").dxTextBox({
                label: "Dato 3",
                name: "TxtParametrosGenerales_Params_StrParam3Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam3Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam3Producto,
                onValueChanged: function (data) {
                    Datos_StrParam3Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam3Producto = datos.StrParam3Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam3Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam4Producto").dxTextBox({
                label: "Dato 4",
                name: "TxtParametrosGenerales_Params_StrParam4Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam4Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam4Producto,
                onValueChanged: function (data) {
                    Datos_StrParam4Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam4Producto = datos.StrParam4Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam4Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam5Producto").dxTextBox({
                label: "Dato 5",
                name: "TxtParametrosGenerales_Params_StrParam5Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam5Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam5Producto,
                onValueChanged: function (data) {
                    Datos_StrParam5Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam5Producto = datos.StrParam5Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam5Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam6Producto").dxTextBox({
                label: "Dato 6",
                name: "TxtParametrosGenerales_Params_StrParam6Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam6Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam6Producto,
                onValueChanged: function (data) {
                    Datos_StrParam6Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam6Producto = datos.StrParam6Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam6Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam7Producto").dxTextBox({
                label: "Dato 7",
                name: "TxtParametrosGenerales_Params_StrParam7Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam7Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam7Producto,
                onValueChanged: function (data) {
                    Datos_StrParam7Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam7Producto = datos.StrParam7Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam7Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam8Producto").dxTextBox({
                label: "Dato 8",
                name: "TxtParametrosGenerales_Params_StrParam8Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam8Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam8Producto,
                onValueChanged: function (data) {
                    Datos_StrParam8Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam8Producto = datos.StrParam8Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam8Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrParam9Producto").dxTextBox({
                label: "Dato 9",
                name: "TxtParametrosGenerales_Params_StrParam9Producto",
                accessKey: "TxtParametrosGenerales_Params_StrParam9Producto",
                mode: "text",
                disabled: true,
                value: datos.StrParam9Producto,
                onValueChanged: function (data) {
                    Datos_StrParam9Producto = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrParam9Producto = datos.StrParam9Producto;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrParam9Producto");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam1ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam1ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam1ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam1ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam1ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam1ProductoAncho = datos.IntParam1ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam1ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam2ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam2ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam2ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam2ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam2ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam2ProductoAncho = datos.IntParam2ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam2ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam3ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam3ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam3ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam3ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam3ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam3ProductoAncho = datos.IntParam3ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam3ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam4ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam4ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam4ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam4ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam4ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam4ProductoAncho = datos.IntParam4ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam4ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam5ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam5ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam5ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam5ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam5ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam5ProductoAncho = datos.IntParam5ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam5ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam6ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam6ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam6ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam6ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam6ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam6ProductoAncho = datos.IntParam6ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam6ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam7ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam7ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam7ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam7ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam7ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam7ProductoAncho = datos.IntParam7ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam7ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam8ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam8ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam8ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam8ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam8ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam8ProductoAncho = datos.IntParam8ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam8ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntParam9ProductoAncho").dxNumberBox({
                name: "TxtParametrosGenerales_Params_IntParam9ProductoAncho",
                accessKey: "TxtParametrosGenerales_Params_IntParam9ProductoAncho",
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntParam9ProductoAncho,
                onValueChanged: function (data) {
                    Datos_IntParam9ProductoAncho = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntParam9ProductoAncho = datos.IntParam9ProductoAncho;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntParam9ProductoAncho");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro1").dxTextBox({
                label: "Parámetro 1",
                name: "TxtParametrosGenerales_Params_StrProductoParametro1",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro1",
                mode: "text",
                disabled: true,
                value: datos.StrProductoParametro1,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro1 = datos.StrProductoParametro1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro2").dxTextBox({
                label: "Parámetro 2",
                name: "TxtParametrosGenerales_Params_StrProductoParametro2",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro2",
                mode: "text",
                disabled: true,
                value: datos.StrProductoParametro2,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro2 = datos.StrProductoParametro2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro3").dxTextBox({
                label: "Parámetro 3",
                name: "TxtParametrosGenerales_Params_StrProductoParametro3",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro3",
                mode: "text",
                disabled: true,
                value: datos.StrProductoParametro3,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro3 = datos.StrProductoParametro3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro3");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro4").dxTextBox({
                label: "Parámetro 4",
                name: "TxtParametrosGenerales_Params_StrProductoParametro4",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro4",
                mode: "text",
                disabled: true,
                value: datos.StrProductoParametro4,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro4 = datos.StrProductoParametro4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro4");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro5").dxTextBox({
                label: "Parámetro 5",
                name: "TxtParametrosGenerales_Params_StrProductoParametro5",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro5",
                mode: "text",
                disabled: true,
                value: datos.StrProductoParametro5,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro5 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro5 = datos.StrProductoParametro5;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro5");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrProductoParametro6").dxTextBox({
                label: "Parámetro 6",
                name: "TxtParametrosGenerales_Params_StrProductoParametro6",
                accessKey: "TxtParametrosGenerales_Params_StrProductoParametro6",
                mode: "text",
                disabled: true,
                tabIndex: 10532156,
                value: datos.StrProductoParametro6,
                onValueChanged: function (data) {
                    Datos_StrProductoParametro6 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrProductoParametro6 = datos.StrProductoParametro6;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrProductoParametro6");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_BitProductoConsultaCodAlt").dxCheckBox({
                text: 'Consulta Código Alterno',
                value: datos.BitProductoConsultaCodAlt,
                tabIndex: 10532157,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_BitProductoConsultaCodAlt = data.value;
                },
                onContentReady: function (data) {
                    Datos_BitProductoConsultaCodAlt = datos.BitProductoConsultaCodAlt;
                    $('#TxtParametrosGenerales_Params_BitProductoConsultaCodAlt').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_BitProductoConsultaCodAlt");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_IntLabel1Doc").dxSelectBox({
                label: "Campo 1",
                name: "TxtParametrosGenerales_Params_IntLabel1Doc",
                accessKey: "TxtParametrosGenerales_Params_IntLabel1Doc",
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: MuestraLabelDoc
                }),
                disabled: true,
                value: datos.IntLabel1Doc,
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                onValueChanged: function (data) {
                    Datos_IntLabel1Doc = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntLabel1Doc = datos.IntLabel1Doc;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntLabel1Doc");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntLabel2Doc").dxSelectBox({
                label: "Campo 2",
                name: "TxtParametrosGenerales_Params_IntLabel2Doc",
                accessKey: "TxtParametrosGenerales_Params_IntLabel2Doc",
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: MuestraLabelDoc
                }),
                disabled: true,
                value: datos.IntLabel2Doc,
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                onValueChanged: function (data) {
                    Datos_IntLabel2Doc = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntLabel2Doc = datos.IntLabel2Doc;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntLabel2Doc");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntLabel3Doc").dxSelectBox({
                label: "Campo 3",
                name: "TxtParametrosGenerales_Params_IntLabel3Doc",
                accessKey: "TxtParametrosGenerales_Params_IntLabel3Doc",
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: MuestraLabelDoc
                }),
                disabled: true,
                value: datos.IntLabel3Doc,
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                onValueChanged: function (data) {
                    Datos_IntLabel3Doc = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntLabel3Doc = datos.IntLabel3Doc;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntLabel3Doc");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrDocParametro1").dxTextBox({
                label: "ParamDoc 1",
                name: "TxtParametrosGenerales_Params_StrDocParametro1",
                accessKey: "TxtParametrosGenerales_Params_StrDocParametro1",
                tabIndex: 10532161,
                mode: "text",
                disabled: true,
                value: datos.StrDocParametro1,
                onValueChanged: function (data) {
                    Datos_StrDocParametro1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDocParametro1 = datos.StrDocParametro1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrDocParametro1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntF4ListasDePrecio").dxCheckBox({
                text: 'Lista de Precios F4',
                value: datos.IntF4ListasDePrecio,
                tabIndex: 10532162,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntF4ListasDePrecio = data.value;

                    if (funcion_formulario == "Editar" && Datos_IntF4ListasDePrecio == 1) {
                        if (Datos_IntF4TodasListas == 0) {
                            $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: false });
                            $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: false });
                        }
                        $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ disabled: false });
                    } else if (funcion_formulario == "Editar" && Datos_IntF4ListasDePrecio == 0) {
                        $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: true });
                        $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: true });
                        $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ disabled: true });
                    } else {
                        $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: true });
                        $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: true });
                        $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ disabled: true });
                    };
                },
                onContentReady: function (data) {
                    Datos_IntF4ListasDePrecio = datos.IntF4ListasDePrecio;
                    $('#TxtParametrosGenerales_Params_IntF4ListasDePrecio').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntF4ListasDePrecio");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({
                label: "Campo 1",
                name: "TxtParametrosGenerales_Params_StrF4Dato1",
                accessKey: "TxtParametrosGenerales_Params_StrF4Dato1",
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Descripcion",
                    data: ListaPreciosF4
                }),
                disabled: true,
                value: datos.StrF4Dato1,
                displayExpr: "Descripcion",
                valueExpr: "Descripcion",
                onValueChanged: function (data) {
                    Datos_StrF4Dato1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrF4Dato1 = datos.StrF4Dato1;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrF4Dato1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({
                label: "Campo 2",
                name: "TxtParametrosGenerales_Params_StrF4Dato2",
                accessKey: "TxtParametrosGenerales_Params_StrF4Dato2",
                tabIndex: 10532164,
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Descripcion",
                    data: ListaPreciosF4
                }),
                disabled: true,
                value: datos.StrF4Dato2,
                displayExpr: "Descripcion",
                valueExpr: "Descripcion",
                onValueChanged: function (data) {
                    Datos_StrF4Dato2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrF4Dato2 = datos.StrF4Dato2;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrF4Dato2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({
                text: 'Todas las listas de precio',
                value: datos.IntF4TodasListas,
                tabIndex: 10532165,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntF4TodasListas = data.value;

                    if (funcion_formulario == "Editar" && Datos_IntF4TodasListas == 1) {
                        $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: true });
                        $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: true });
                    } else if (funcion_formulario == "Editar" && Datos_IntF4TodasListas == 0) {
                        $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: false });
                        $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: false });
                    };
                },
                onContentReady: function (data) {
                    Datos_IntF4TodasListas = datos.IntF4TodasListas;
                    $('#TxtParametrosGenerales_Params_IntF4TodasListas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntF4TodasListas");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_StrF8Dato1").dxSelectBox({
                label: "Campo 1",
                name: "TxtParametrosGenerales_Params_StrF8Dato1",
                accessKey: "TxtParametrosGenerales_Params_StrF8Dato1",
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Descripcion",
                    data: ListaCampo1F6
                }),
                disabled: true,
                value: datos.StrF8Dato1,
                displayExpr: "Descripcion",
                valueExpr: "Descripcion",
                onValueChanged: function (data) {
                    Datos_StrF8Dato1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrF8Dato1 = datos.StrF8Dato1;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrF8Dato1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_StrF8Dato2").dxSelectBox({
                label: "Campo 2",
                name: "TxtParametrosGenerales_Params_StrF8Dato2",
                accessKey: "TxtParametrosGenerales_Params_StrF8Dato2",
                tabIndex: 10532167,
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Descripcion",
                    data: ListaCampo2F6
                }),
                disabled: true,
                value: datos.StrF8Dato2,
                displayExpr: "Descripcion",
                valueExpr: "Descripcion",
                onValueChanged: function (data) {
                    Datos_StrF8Dato2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrF8Dato2 = datos.StrF8Dato2;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_StrF8Dato2");
                    }
                }
            });

            $("#TxtParametrosGenerales_Params_IntF8SoloBodega").dxCheckBox({
                text: 'Solo Bodega',
                value: datos.IntF8SoloBodega,
                tabIndex: 10532168,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntF8SoloBodega = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntF8SoloBodega = datos.IntF8SoloBodega;
                    $('#TxtParametrosGenerales_Params_IntF8SoloBodega').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntF8SoloBodega");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_IntF6TodasListas").dxCheckBox({
                text: 'Todas las listas de precio',
                value: datos.IntF6TodasListas,
                tabIndex: 10532169,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntF6TodasListas = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntF6TodasListas = datos.IntF6TodasListas;
                    $('#TxtParametrosGenerales_Params_IntF6TodasListas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntF6TodasListas");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo").dxCheckBox({
                text: 'Muestra productos sin saldo',
                value: datos.IntF6ProdutosSinSaldo,
                tabIndex: 10532170,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntF6ProdutosSinSaldo = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntF6ProdutosSinSaldo = datos.IntF6ProdutosSinSaldo;
                    $('#TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo");
                        }
                    });
                }
            });


            //Campos Pestaña Administrativo
            //if (sessionStorage.getItem("AplicacionCodigo") == 23 || sessionStorage.getItem("AplicacionCodigo") == 26) {

            //$("#tabs_parametros_Admin").show();

            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({
                label: "Valor",
                name: "TxtPrm_AdminGeneral_StrFormatoValor",
                accessKey: "TxtPrm_AdminGeneral_StrFormatoValor",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrFormatoValor,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoValor = "n0";
                    } else {
                        Datos_StrFormatoValor = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValor = datos.StrFormatoValor;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_StrFormatoValor");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({
                label: "Valor D",
                name: "TxtPrm_AdminGeneral_StrFormatoValorD",
                accessKey: "TxtPrm_AdminGeneral_StrFormatoValorD",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrFormatoValorD,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoValorD = "n0";
                    } else {
                        Datos_StrFormatoValorD = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValorD = datos.StrFormatoValorD;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_StrFormatoValorD");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({
                label: "Precio",
                name: "TxtPrm_AdminGeneral_StrFormatoPrecio",
                accessKey: "TxtPrm_AdminGeneral_StrFormatoPrecio",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrFormatoPrecio,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoPrecio = "n0";
                    } else {
                        Datos_StrFormatoPrecio = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoPrecio = datos.StrFormatoPrecio;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_StrFormatoPrecio");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({
                label: "Cantidad",
                name: "TxtPrm_AdminGeneral_StrFormatoCantidad",
                accessKey: "TxtPrm_AdminGeneral_StrFormatoCantidad",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrFormatoCantidad,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoCantidad = "n0";
                    } else {
                        Datos_StrFormatoCantidad = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoCantidad = datos.StrFormatoCantidad;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_StrFormatoCantidad");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({
                label: "Porcentaje",
                name: "TxtPrm_AdminGeneral_StrFormatoPorcentaje",
                accessKey: "TxtPrm_AdminGeneral_StrFormatoPorcentaje",
                mask: 'pX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrFormatoPorcentaje,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'p0');
                        Datos_StrFormatoPorcentaje = "p0";
                    } else {
                        Datos_StrFormatoPorcentaje = "p" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoPorcentaje = datos.StrFormatoPorcentaje;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_StrFormatoPorcentaje");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({
                label: "Valor",
                name: "TxtPrm_AdminGeneral_IntDecimalesAdm",
                accessKey: "TxtPrm_AdminGeneral_IntDecimalesAdm",
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "70%",
                disabled: true,
                value: datos.IntDecimalesAdm,
                onValueChanged: function (data) {
                    Datos_IntDecimalesAdm = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesAdm = datos.IntDecimalesAdm;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntDecimalesAdm");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({
                label: "Valor D",
                name: "TxtPrm_AdminGeneral_IntDecimalesAdmD",
                accessKey: "TxtPrm_AdminGeneral_IntDecimalesAdmD",
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "70%",
                disabled: true,
                value: datos.IntDecimalesAdmD,
                onValueChanged: function (data) {
                    Datos_IntDecimalesAdmD = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesAdmD = datos.IntDecimalesAdmD;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntDecimalesAdmD");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({
                label: "Precio",
                name: "TxtPrm_AdminGeneral_IntDecimalesPrecio",
                accessKey: "TxtPrm_AdminGeneral_IntDecimalesPrecio",
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "70%",
                disabled: true,
                value: datos.IntDecimalesPrecio,
                onValueChanged: function (data) {
                    Datos_IntDecimalesPrecio = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesPrecio = datos.IntDecimalesPrecio;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntDecimalesPrecio");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({
                label: "Cantidad",
                name: "TxtPrm_AdminGeneral_IntDecimalesCan",
                accessKey: "TxtPrm_AdminGeneral_IntDecimalesCan",
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "70%",
                disabled: true,
                value: datos.IntDecimalesCan,
                onValueChanged: function (data) {
                    Datos_IntDecimalesCan = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesCan = datos.IntDecimalesCan;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntDecimalesCan");
                    }
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({
                label: "Porcentaje",
                name: "TxtPrm_AdminGeneral_IntDecimalesPorcentaje",
                accessKey: "TxtPrm_AdminGeneral_IntDecimalesPorcentaje",
                tabIndex: 10532210,
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "70%",
                disabled: true,
                value: datos.IntDecimalesPorcentaje,
                onValueChanged: function (data) {
                    Datos_IntDecimalesPorcentaje = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesPorcentaje = datos.IntDecimalesPorcentaje;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntDecimalesPorcentaje");
                    }
                }
            });

            $("#TxtParametrosGenerales_ValidaCaso").dxCheckBox({
                text: 'Valida Vigencia Contrato',
                value: datos.IntCasoValidaContrato,
                tabIndex: 10532899,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntCasoValidaContrato = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCasoValidaContrato = datos.IntCasoValidaContrato;
                    $('#TxtParametrosGenerales_ValidaCaso').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_ValidaCaso");
                        }
                    });
                }
            });

            //CAMPOS EDICION 1 HAPPGI PLUS

            //-- Subtab Inventarios del tab Administrativo
            $("#TxtParametrosGenerales_KardexPorDefecto").dxCheckBox({
                text: 'Kardex por defecto',
                value: datos.KardexDef,
                tabIndex: 10532211,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_KardexPorDefecto = data.value;
                },
                onContentReady: function (data) {
                    Datos_KardexPorDefecto = datos.KardexDef;
                    $('#TxtParametrosGenerales_KardexPorDefecto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_KardexPorDefecto");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_PrimeroEntradas").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Primero entradas',
                tabIndex: 10532212,
                disabled: true,
                value: datos.IntProcesaPEntradas,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPrimeroEntradas = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPrimeroEntradas = datos.IntProcesaPEntradas;
                    $('#TxtParametrosGenerales_PrimeroEntradas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_PrimeroEntradas");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Saldos").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Saldos (0)',
                tabIndex: 10532213,
                disabled: true,
                value: datos.IntSaldoCero,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntSaldos = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntSaldos = datos.IntSaldoCero;
                    $('#TxtParametrosGenerales_Saldos').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Saldos");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_ValidaCosteoSalidas").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Valida costeo salidas',
                disabled: true,
                tabIndex: 10532214,
                value: datos.IntValidaCosteoSalidas,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntValidaCosteoSalidas = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntValidaCosteoSalidas = datos.IntValidaCosteoSalidas;
                    $('#TxtParametrosGenerales_ValidaCosteoSalidas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_ValidaCosteoSalidas");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_CostoSaldoNegativo").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Costo con Saldo Negativo',
                disabled: true,
                value: datos.IntCostoSaldoNegativo,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntCostoSaldoNegativo = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCostoSaldoNegativo = datos.IntCostoSaldoNegativo;
                }
            });

            $("#TxtParametrosGenerales_GenInv_IntInvUbicacion").dxCheckBox({
                text: '**Ubicación**',
                value: datos.IntInvUbicacion,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInvUbicacion = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInvUbicacion = datos.IntInvUbicacion;
                }
            });

            $("#TxtParametrosGenerales_Valuacion").dxRadioGroup({
                items: datos_valuacion,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                tabIndex: 10532215,
                value: datos_valuacion[SeleccionarItem(datos_valuacion, datos.IntValuacionInventario)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntValuacionInventario = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntValuacionInventario = datos_valuacion[SeleccionarItem(datos_valuacion, datos.IntValuacionInventario)].Codigo;

                    $('#TxtParametrosGenerales_Valuacion').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtParametrosGenerales_Costeo").focus();
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_CostoBodega").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Costo por Bodega',
                disabled: true,
                value: datos.IntCostoBodega,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntCostoBodega = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCostoBodega = datos.IntCostoBodega;
                }
            });

            $("#TxtParametrosGenerales_Costeo").dxRadioGroup({
                items: datos_costeo,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                tabIndex: 10532216,
                value: datos_costeo[SeleccionarItem(datos_costeo, datos.IntKardexAut)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntKardexAut = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntKardexAut = datos_costeo[SeleccionarItem(datos_costeo, datos.IntKardexAut)].Codigo;

                    $('#TxtParametrosGenerales_Costeo').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            if ($rootScope.Edicion > 1) {
                                $("#TxtParametrosGenerales_IntInventarioLote").focus();
                            } else {
                                $("#TxtParametrosGenerales_IncluyeDescuento").focus();
                            }
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntInventarioLote").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Lote',
                disabled: true,
                tabIndex: 10532217,
                value: datos.IntInventarioLote,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInvLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInvLote = datos.IntInventarioLote;
                    $('#TxtParametrosGenerales_IntInventarioLote').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntInventarioLote");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntInvTalla").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Talla',
                disabled: true,
                tabIndex: 10532218,
                value: datos.IntInvTalla,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInvTalla = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInvTalla = datos.IntInvTalla;
                    $('#TxtParametrosGenerales_IntInvTalla').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntInvTalla");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntInvColor").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Color',
                disabled: true,
                tabIndex: 10532219,
                value: datos.IntInvColor,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInvColor = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInvColor = datos.IntInvColor;
                    $('#TxtParametrosGenerales_IntInvColor').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntInvColor");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_StrNombreLote").dxTextBox({
                tabIndex: 10532220,
                name: "TxtParametrosGenerales_StrNombreLote",
                accessKey: "TxtParametrosGenerales_StrNombreLote",
                mode: "text",
                width: "90%",
                disabled: true,
                value: datos.StrNombreLote,
                onValueChanged: function (data) {
                    Datos_StrNombreLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrNombreLote = datos.StrNombreLote;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrNombreLote");
                    }
                }
            });

            $("#TxtParametrosGenerales_StrInvDesTalla").dxTextBox({
                tabIndex: 10532221,
                name: "TxtParametrosGenerales_StrInvDesTalla",
                accessKey: "TxtParametrosGenerales_StrInvDesTalla",
                mode: "text",
                width: "90%",
                disabled: true,
                value: datos.StrInvDesTalla,
                onValueChanged: function (data) {
                    Datos_StrInvDesTalla = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrInvDesTalla = datos.StrInvDesTalla;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrInvDesTalla");
                    }
                }
            });

            $("#TxtParametrosGenerales_StrInvDesColor").dxTextBox({
                tabIndex: 10532222,
                name: "TxtParametrosGenerales_StrInvDesColor",
                accessKey: "TxtParametrosGenerales_StrInvDesColor",
                mode: "text",
                width: "90%",
                disabled: true,
                value: datos.StrInvDesColor,
                onValueChanged: function (data) {
                    Datos_StrInvDesColor = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrInvDesColor = datos.StrInvDesColor;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrInvDesColor");
                    }
                }
            });

            $("#TxtParametrosGenerales_IntFechaLote").dxCheckBox({
                text: 'Fecha Vence',
                disabled: true,
                tabIndex: 10532223,
                value: datos.IntFechaLote,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFechaLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFechaLote = datos.IntFechaLote;
                    $('#TxtParametrosGenerales_IntFechaLote').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntFechaLote");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_GenInv_IntUbicacionLote").dxCheckBox({
                text: '**Ubicación**',
                value: datos.IntUbicacionLote,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntUbicacionLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntUbicacionLote = datos.IntUbicacionLote;
                }
            });

            $("#TxtParametrosGenerales_GenInv_IntUltUbicacionLote").dxCheckBox({
                text: '**Ultima Ubicación**',
                value: datos.IntUltUbicacionLote,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntUltUbicacionLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntUltUbicacionLote = datos.IntUltUbicacionLote;
                }
            });

            $("#TxtParametrosGenerales_GenInv_IntUsuarioLote").dxCheckBox({
                text: '**Usuario Ubicación**',
                value: datos.IntUsuarioLote,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntUsuarioLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntUsuarioLote = datos.IntUsuarioLote;
                }
            });

            $("#TxtParametrosGenerales_GenInv_IntPesoLote").dxCheckBox({
                text: '**Peso**',
                value: datos.IntPesoLote,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPesoLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPesoLote = datos.IntPesoLote;
                }
            });

            $("#TxtParametrosGenerales_IntCostoLote").dxCheckBox({
                text: 'Costo x Lote',
                disabled: true,
                tabIndex: 10532224,
                value: datos.IntCostoLote,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntCostoLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCostoLote = datos.IntCostoLote;
                    $('#TxtParametrosGenerales_IntCostoLote').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntCostoLote");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntFactorLote").dxCheckBox({
                text: 'Factor',
                disabled: true,
                tabIndex: 10532225,
                value: datos.IntFactorLote,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFactorLote = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFactorLote = datos.IntFactorLote;
                    $('#TxtParametrosGenerales_IntFactorLote').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntFactorLote");
                        }
                    });
                }
            });

            //Cartera Formca CXC
            $("#TxtParametrosGenerales_CarteraFormaCxC").dxRadioGroup({
                items: datos_FormaCartera,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                tabIndex: 0000,
                value: datos_FormaCartera[SeleccionarItem(datos_FormaCartera, datos.IntCalculaCartera)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntCalculaCartera = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCalculaCartera = datos_FormaCartera[SeleccionarItem(datos_FormaCartera, datos.IntCalculaCartera)].Codigo;

                    $('#TxtParametrosGenerales_CarteraFormaCxC').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_CarteraFormaCxC");
                        }
                    });
                }
            });

            //Cartera Forma CxP
            $("#TxtParametrosGenerales_CarteraFormaCxP").dxRadioGroup({
                items: datos_FormaCartera,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                tabIndex: 0000,
                value: datos_FormaCartera[SeleccionarItem(datos_FormaCartera, datos.IntFormaCarteraCXP)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntFormaCarteraCXP = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFormaCarteraCXP = datos_FormaCartera[SeleccionarItem(datos_FormaCartera, datos.IntFormaCarteraCXP)].Codigo;

                    $('#TxtParametrosGenerales_CarteraFormaCxP').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_CarteraFormaCxP");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_ControlDias").dxRadioGroup({
                items: datos_controlDias,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                tabIndex: 0000,
                value: datos_controlDias[SeleccionarItem(datos_controlDias, datos.IntControlDiasCartera)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntControlDiasCartera = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntControlDiasCartera = datos_controlDias[SeleccionarItem(datos_controlDias, datos.IntControlDiasCartera)].Codigo;

                    $('#TxtParametrosGenerales_ControlDias').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_ControlDias");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_DiasBloqueo").dxNumberBox({
                label: "Dias",
                name: "TxtParametrosGenerales_DiasBloqueo",
                accessKey: "TxtParametrosGenerales_DiasBloqueo",
                tabIndex: 0000,
                showSpinButtons: true,
                min: 0,
                //width: "70%",
                disabled: true,
                value: datos.IntDiasBloqueoCartera,
                onValueChanged: function (data) {
                    Datos_IntDiasBloqueoCartera = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDiasBloqueoCartera = datos.IntDiasBloqueoCartera;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_DiasBloqueo");
                    }
                }
            });

            $("#TxtParametrosGenerales_IncluyeDescuento").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Incluye Descuento',
                disabled: true,
                tabIndex: 10532226,
                value: datos.IntIncluyeDescuentoEnCosto,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntIncluyeDescuento = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntIncluyeDescuento = datos.IntIncluyeDescuentoEnCosto;
                    $('#TxtParametrosGenerales_IncluyeDescuento').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IncluyeDescuento");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_PorDivision").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Por División',
                disabled: true,
                tabIndex: 10532227,
                value: datos.IntFormaCosteo,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPorDivision = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPorDivision = datos.IntFormaCosteo;
                    $('#TxtParametrosGenerales_PorDivision').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_PorDivision");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                disabled: true,
                tabIndex: 10532228,
                value: datos.IntPorUtilidadSobreVenta,
                text: '% Utilidad Sobre Venta',
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntUtilidadVenta = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntUtilidadVenta = datos.IntPorUtilidadSobreVenta;
                    $('#TxtParametrosGenerales_UtilidadVenta').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_UtilidadVenta");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_PrecioCosto").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Precio 1% Costo',
                value: datos.IntActualizaPrecio1,
                disabled: true,
                tabIndex: 10532229,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntActualizaPrecio1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntActualizaPrecio1 = datos.IntActualizaPrecio1;
                    $('#TxtParametrosGenerales_PrecioCosto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_PrecioCosto");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_ActualizacionAutomatica").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Actualización Automática',
                disabled: true,
                tabIndex: 10532230,
                value: datos.IntActualizaPrecioAuto,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntActualizacionAutomatica = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntActualizacionAutomatica = datos.IntActualizaPrecioAuto;
                    $('#TxtParametrosGenerales_ActualizacionAutomatica').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_ActualizacionAutomatica");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_Redondear").dxSelectBox({
                label: "Redondear",
                name: "TxtParametrosGenerales_Redondear",
                accessKey: "TxtParametrosGenerales_Redondear",
                tabIndex: 10532231,
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: datos_redondear
                }),
                disabled: true,
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                value: datos.IntReordenar,
                onValueChanged: function (data) {
                    Datos_IntRedondear = data.value;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Redondear");
                    }
                }
            });

            //-- Subtab Documentos del tab Administrativo

            Datos_StrIvaGeneral = datos.StrIvaGeneral;
            CargarListaLookup("/api/TarifasIva/ObtenerLista?true&valida_permiso=false", "TxtParametrosGenerales_StrIvaGeneral", "", "IntIdIva", "StrDescripcion", 10532237);
            $("#TxtParametrosGenerales_StrIvaGeneral").dxLookup({
                label: "Iva General",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.StrIvaGeneral,
                onContentReady: function (data) {
                    Datos_StrIvaGeneral = datos.StrIvaGeneral;
                },
                onValueChanged: function (e) {
                    Datos_StrIvaGeneral = e.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrIvaGeneral");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrIvaGeneral");
                }

            });

            $("#TxtParametrosGenerales_IntDescLista").dxCheckBox({
                //tabIndex: opcion_permiso + 1007,
                text: 'Descuento Lista',
                disabled: true,
                tabIndex: 10532232,
                value: datos.IntDescLista,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntDescLista = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDescLista = datos.IntDescLista;
                    $('#TxtParametrosGenerales_IntDescLista').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntDescLista");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_StrDescSerie").dxTextBox({
                label: "Serie",
                name: "TxtParametrosGenerales_StrDescSerie",
                accessKey: "TxtParametrosGenerales_StrDescSerie",
                mode: "text",
                tabIndex: 10532233,
                //width: "70%",
                disabled: true,
                value: datos.StrDescSerie,
                onValueChanged: function (data) {
                    Datos_StrDescSerie = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDescSerie = datos.StrDescSerie;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrDescSerie");
                    }
                }
            });

            $("#TxtParametrosGenerales_StrDescSerie1").dxTextBox({
                label: "Serie 1",
                name: "TxtParametrosGenerales_StrDescSerie1",
                accessKey: "TxtParametrosGenerales_StrDescSerie1",
                mode: "text",
                tabIndex: 10532234,
                //width: "70%",
                disabled: true,
                value: datos.StrDescSerie1,
                onValueChanged: function (data) {
                    Datos_StrDescSerie1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDescSerie1 = datos.StrDescSerie1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrDescSerie1");
                    }
                }
            });

            $("#TxtParametrosGenerales_StrDescSerie2").dxTextBox({
                label: "Serie 2",
                name: "TxtParametrosGenerales_StrDescSerie2",
                accessKey: "TxtParametrosGenerales_StrDescSerie2",
                mode: "text",
                tabIndex: 10532235,
                //width: "70%",
                disabled: true,
                value: datos.StrDescSerie2,
                onValueChanged: function (data) {
                    Datos_StrDescSerie2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDescSerie2 = datos.StrDescSerie2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrDescSerie2");
                    }
                }
            });

            $("#TxtParametrosGenerales_StrDescSerie3").dxTextBox({
                label: "Serie 3",
                name: "TxtParametrosGenerales_StrDescSerie3",
                accessKey: "TxtParametrosGenerales_StrDescSerie3",
                mode: "text",
                tabIndex: 10532236,
                //width: "70%",
                disabled: true,
                value: datos.StrDescSerie3,
                onValueChanged: function (data) {
                    Datos_StrDescSerie3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDescSerie3 = datos.StrDescSerie3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_StrDescSerie3");
                    }
                }
            });

            $("#TxtPrm_AdminFormato_StrCampo1").dxTextBox({
                name: "TxtPrm_AdminFormato_StrCampo1",
                accessKey: "TxtPrm_AdminFormato_StrCampo1",
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrCampo1,
                onValueChanged: function (data) {
                    Datos_StrCampo1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCampo1 = datos.StrCampo1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminFormato_StrCampo1");
                    }
                }
            });

            $("#TxtPrm_AdminFormato_StrCampo2").dxTextBox({
                name: "TxtPrm_AdminFormato_StrCampo2",
                accessKey: "TxtPrm_AdminFormato_StrCampo2",
                //tabIndex: 10,
                tabIndex: 10532800,
                mode: "text",
                //width: "70%",
                disabled: true,
                value: datos.StrCampo2,
                onValueChanged: function (data) {
                    Datos_StrCampo2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCampo2 = datos.StrCampo2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminFormato_StrCampo2");
                    }
                }
            });

            //Campos de pestaña POS Administrativo
            $("#TxtPrm_AdminPos_Banco").dxCheckBox({
                text: 'Bancos en Forma de Pago',
                value: datos.IntMostrarBanco,
                //tabIndex: 11,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntMostrarBanco = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMostrarBanco = datos.IntMostrarBanco;
                    $('#TxtPrm_AdminPos_Banco').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminPos_Banco");
                        }
                    });
                }
            });

            Datos_IntFormatoTerceroPuntos = datos.IntFormatoTerceroPuntos;
            CargarListaLookup("/api/FormatosNet/ConsultarNew?codigo=*&tipo=8&valida_permiso=false", "TxtPrm_AdminGeneral_IntFormatoTerceroPuntos", "", "IntIdFormato", "StrNombre", 10532211);
            $("#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos").dxLookup({
                label: "Puntos",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntFormatoTerceroPuntos,
                onContentReady: function (data) {
                    Datos_IntFormatoTerceroPuntos = datos.IntFormatoTerceroPuntos;
                },
                onValueChanged: function (e) {
                    Datos_IntFormatoTerceroPuntos = e.value;
                    TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntFormatoTerceroPuntos");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtPrm_AdminGeneral_IntFormatoTerceroPuntos");
                }

            });

            //-- Subtab Formato el tab Administrativo
            $("#TxtPrm_AdminCRM_Parametro1").dxTextBox({
                label: "Parámetro 1",
                name: "TxtPrm_AdminCRM_Parametro1",
                accessKey: "TxtPrm_AdminCRM_Parametro1",
                mode: "text",
                tabIndex: 10532178,
                //width: "70%",
                disabled: true,
                value: datos.StrCrmParametro1,
                onValueChanged: function (data) {
                    Datos_StrCrmParametro1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCrmParametro1 = datos.StrCrmParametro1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_Parametro1");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_Parametro2").dxTextBox({
                label: "Parámetro 2",
                name: "TxtPrm_AdminCRM_Parametro2",
                accessKey: "TxtPrm_AdminCRM_Parametro2",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrCrmParametro2,
                onValueChanged: function (data) {
                    Datos_StrCrmParametro2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCrmParametro2 = datos.StrCrmParametro2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_Parametro2");
                    }
                }
            });

            $("#TxtPrm_AdminCrm_MostrarTransDoc").dxCheckBox({
                text: 'Mostrar Transacción y Documento',
                value: datos.IntMostrarTransDoc,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntMostrarTransDoc = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMostrarTransDoc = datos.IntMostrarTransDoc;
                    $('#TxtPrm_AdminCrm_MostrarTransDoc').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_MostrarTransDoc");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_MostrarFecVen").dxCheckBox({
                text: 'Mostrar Fecha Vencimiento',
                value: datos.IntMostrarFecVen,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntMostrarFecVen = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMostrarFecVen = datos.IntMostrarFecVen;
                    $('#TxtPrm_AdminCrm_MostrarFecVen').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_MostrarFecVen");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_ModFechas").dxCheckBox({
                text: 'Modificar Fechas',
                value: datos.IntModFechas,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntModFechas = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntModFechas = datos.IntModFechas;
                    $('#TxtPrm_AdminCrm_ModFechas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_ModFechas");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_Fecha1").dxCheckBox({
                text: 'Fecha 1',
                value: datos.IntFecha1,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFecha1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFecha1 = datos.IntFecha1;
                    $('#TxtPrm_AdminCrm_Fecha1').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_Fecha1");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_Fecha2").dxCheckBox({
                text: 'Fecha 2',
                value: datos.IntFecha2,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFecha2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFecha2 = datos.IntFecha2;
                    $('#TxtPrm_AdminCrm_Fecha2').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_Fecha2");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_Fecha3").dxCheckBox({
                text: 'Fecha 3',
                value: datos.IntFecha3,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFecha3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFecha3 = datos.IntFecha3;
                    $('#TxtPrm_AdminCrm_Fecha3').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_Fecha3");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCrm_Fecha4").dxCheckBox({
                text: 'Fecha 4',
                value: datos.IntFecha4,
                //tabIndex: 11,
                tabIndex: 0000,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntFecha4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntFecha4 = datos.IntFecha4;
                    $('#TxtPrm_AdminCrm_Fecha4').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_Fecha4");
                        }
                    });
                }
            });

            $("#TxtPrm_AdminCRM_DesFecha1").dxTextBox({
                name: "TxtPrm_AdminCRM_DesFecha1",
                accessKey: "TxtPrm_AdminCRM_DesFecha1",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrDesFecha1,
                onValueChanged: function (data) {
                    Datos_StrDesFecha1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDesFecha1 = datos.StrDesFecha1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_DesFecha1");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_DesFecha2").dxTextBox({
                name: "TxtPrm_AdminCRM_DesFecha2",
                accessKey: "TxtPrm_AdminCRM_DesFecha2",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrDesFecha2,
                onValueChanged: function (data) {
                    Datos_StrDesFecha2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDesFecha2 = datos.StrDesFecha2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_DesFecha2");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_DesFecha3").dxTextBox({
                name: "TxtPrm_AdminCRM_DesFecha3",
                accessKey: "TxtPrm_AdminCRM_DesFecha3",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrDesFecha3,
                onValueChanged: function (data) {
                    Datos_StrDesFecha3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDesFecha3 = datos.StrDesFecha3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_DesFecha3");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_DesFecha4").dxTextBox({
                name: "TxtPrm_AdminCRM_DesFecha4",
                accessKey: "TxtPrm_AdminCRM_DesFecha4",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrDesFecha4,
                onValueChanged: function (data) {
                    Datos_StrDesFecha4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrDesFecha4 = datos.StrDesFecha4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_DesFecha4");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_Parametro3").dxTextBox({
                label: "Parámetro 3",
                name: "TxtPrm_AdminCRM_Parametro3",
                accessKey: "TxtPrm_AdminCRM_Parametro3",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrCrmParametro3,
                onValueChanged: function (data) {
                    Datos_StrCrmParametro3 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCrmParametro3 = datos.StrCrmParametro3;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_Parametro3");
                    }
                }
            });

            $("#TxtPrm_AdminCRM_Parametro4").dxTextBox({
                label: "Parámetro 4",
                name: "TxtPrm_AdminCRM_Parametro4",
                accessKey: "TxtPrm_AdminCRM_Parametro4",
                mode: "text",
                tabIndex: 0000,
                //width: "70%",
                disabled: true,
                value: datos.StrCrmParametro4,
                onValueChanged: function (data) {
                    Datos_StrCrmParametro4 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrCrmParametro4 = datos.StrCrmParametro4;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCRM_Parametro4");
                    }
                }
            });

            $("#TxtPrm_AdminCrm_ColorEstado").dxSelectBox({
                label: "Color Grid",
                name: "TxtPrm_AdminCrm_ColorEstado",
                accessKey: "TxtPrm_AdminCrm_ColorEstado",
                tabIndex: 0000,
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: datos_colorEstado
                }),
                disabled: true,
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                value: datos.IntColorEstado,
                onContentReady: function (data) {
                    Datos_IntColorEstado = datos.IntColorEstado;
                },
                onValueChanged: function (data) {
                    Datos_IntColorEstado = data.value;
                },
                onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_AdminCrm_ColorEstado");
                    }
                }
            });

            //Campos combo tabla de pestaña Defecto
            Bloquear_PG_TipoTercero();
            Set_PG_TipoTercero(datos.TblTiposTerceroDef);
            setTimeout(function () {
                Bloquear_PG_TipoTercero();
            }, 1400);

            Bloquear_PG_Vendedor();
            Set_PG_Vendedor(datos.TblVendedoresDef);
            setTimeout(function () {
                Bloquear_PG_Vendedor();
            }, 1400);

            Bloquear_PG_Ciudad();
            Set_PG_Ciudad(datos.TblCiudadesDef);
            setTimeout(function () {
                Bloquear_PG_Ciudad();
            }, 1400);

            Bloquear_PG_Sector();
            Set_PG_Sector(datos.TblSectoresDef);
            setTimeout(function () {
                Bloquear_PG_Sector();
            }, 1400);

            Bloquear_PG_Barrio();
            Set_PG_Barrio(datos.TblBarriosDef);
            setTimeout(function () {
                Bloquear_PG_Barrio();
            }, 1400);

            Bloquear_PG_Entidad();
            Set_PG_Entidad(datos.TblEntidadesDef);
            setTimeout(function () {
                Bloquear_PG_Entidad();
            }, 1400);

            Bloquear_PG_Sucursal();
            Set_PG_Sucursal(datos.TblSucursalesDef);
            setTimeout(function () {
                Bloquear_PG_Sucursal();
            }, 1400);

            Bloquear_PG_TipoIdDefecto();
            Set_PG_TipoIdDefecto(datos.StrTerTipoIdDef);
            setTimeout(function () {
                Bloquear_PG_TipoIdDefecto();
            }, 1400);

            $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            $("#PG_TelefonoDef").dxTextBox({ value: datos.StrTerTelefonoDef });
            setTimeout(function () {
                $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            }, 1400);

            Bloquear_PG_CCosto();
            Set_PG_CCosto(datos.TblCCostoDef);
            setTimeout(function () {
                Bloquear_PG_CCosto();
            }, 1400);

            Bloquear_PG_SubCCosto();
            Set_PG_SubCCosto(datos.TblSubCCostoDef);
            setTimeout(function () {
                Bloquear_PG_SubCCosto();
            }, 1400);

            Bloquear_PG_Linea();
            Set_PG_Linea(datos.TblLineasDef);
            setTimeout(function () {
                Bloquear_PG_Linea();
            }, 1400);

            Bloquear_PG_Grupo();
            Set_PG_Grupo(datos.TblGruposDef);
            setTimeout(function () {
                Bloquear_PG_Grupo();
            }, 1400);

            Bloquear_PG_Unidad();
            Set_PG_Unidad(datos.TblUnidadesDef);
            setTimeout(function () {
                Bloquear_PG_Unidad();
            }, 1400);

            //Bloquear_PG_Tarifa();
            //Set_PG_Tarifa(datos.TblIvasDef);
            //setTimeout(function () {
            //    Bloquear_PG_Tarifa();
            //}, 1400);

            Datos_TblIvasDef = datos.TblIvasDef;
            CargarListaLookup("/api/TarifasIva/ObtenerLista?true&valida_permiso=false", "txtPG_TarifaIva", "", "IntIdIva", "StrDescripcion", 105328023);
            $("#txtPG_TarifaIva").dxLookup({
                label: "Tarifa IVA",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblIvasDef,
                onContentReady: function (data) {
                    Datos_TblIvasDef = datos.TblIvasDef;
                },
                onValueChanged: function (e) {
                    Datos_TblIvasDef = e.value;
                    TeclaEnterParametrosGenerales("txtPG_TarifaIva");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("txtPG_TarifaIva");
                }
            });

            Datos_TblFormasDePAgoDef = datos.TblFormasDePAgoDef;
            CargarListaLookup("/api/FormasPago/ConsultarNew", "txtPG_FormasDePagoDef", "", "IntIdFormaPago", "StrDescripcion", 105328024);
            $("#txtPG_FormasDePagoDef").dxLookup({
                label: "Forma Pago",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: Number(datos.TblFormasDePAgoDef),
                onContentReady: function (data) {
                    Datos_TblFormasDePAgoDef = datos.TblFormasDePAgoDef;
                },
                onValueChanged: function (e) {
                    Datos_TblFormasDePAgoDef = e.value;
                    TeclaEnterParametrosGenerales("txtPG_FormasDePagoDef");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("txtPG_FormasDePagoDef");
                }
            });

            Datos_TblActividadDef = datos.TblActividadDef;
            CargarListaLookup("/api/Actividades/ConsultarNew?valida_permiso=false", "txtCRM_TblActividadDef", "", "StrIdActividad", "StrDescripcion");
            $("#txtCRM_TblActividadDef").dxLookup({
                label: "Actividad",
                tabIndex: 10532891,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblActividadDef,
                onContentReady: function (data) {
                    Datos_TblActividadDef = datos.TblActividadDef;
                },
                onValueChanged: function (e) {
                    Datos_TblActividadDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblActividadDef");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("txtCRM_TblActividadDef");
                },
            });

            Datos_TblCausasDef = datos.TblCausasDef;
            CargarListaLookup("/api/Causas/ConsultarNew?valida_permiso=false", "txtCRM_TblCausasDef", "", "StrIdCausa", "StrDescripcion");
            $("#txtCRM_TblCausasDef").dxLookup({
                label: "Causa",
                tabIndex: 10532892,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblCausasDef,
                onContentReady: function (data) {
                    Datos_TblCausasDef = datos.TblCausasDef;
                },
                onValueChanged: function (e) {
                    Datos_TblCausasDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblCausasDef");
                }
            });

            Datos_TblDiagnosticosDef = datos.TblDiagnosticosDef;
            CargarListaLookup("/api/Diagnosticos/ConsultarNew?valida_permiso=false", "txtCRM_TblDiagnosticosDef", "", "StrIdDiagnostico", "StrDescripcion");
            $("#txtCRM_TblDiagnosticosDef").dxLookup({
                label: "Diagnóstico",
                tabIndex: 10532893,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblDiagnosticosDef,
                onContentReady: function (data) {
                    Datos_TblDiagnosticosDef = datos.TblDiagnosticosDef;
                },
                onValueChanged: function (e) {
                    Datos_TblDiagnosticosDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblDiagnosticosDef");
                }
            });

            Datos_TblTiposEventoDef = datos.TblTiposEventoDef;
            CargarListaLookup("/api/TiposEvento/ConsultarNew?valida_permiso=false", "txtCRM_TblTiposEventoDef", "", "StrIdTipo", "StrDescripcion");
            $("#txtCRM_TblTiposEventoDef").dxLookup({
                label: "Tipo Evento",
                tabIndex: 10532894,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblTiposEventoDef,
                onContentReady: function (data) {
                    Datos_TblTiposEventoDef = datos.TblTiposEventoDef;
                },
                onValueChanged: function (e) {
                    Datos_TblTiposEventoDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblTiposEventoDef");
                },
            });

            Datos_TblNivelEventoDef = datos.TblNivelEventoDef;
            CargarListaLookup("/api/NivelEvento/ConsultarNew?valida_permiso=false", "txtCRM_TblNivelEventoDef", "", "IntIdNivel", "StrDescripcion");
            $("#txtCRM_TblNivelEventoDef").dxLookup({
                label: "Nivel",
                tabIndex: 10532895,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: Number(datos.TblNivelEventoDef),
                onContentReady: function (data) {
                    Datos_TblNivelEventoDef = datos.TblNivelEventoDef;
                },
                onValueChanged: function (e) {
                    Datos_TblNivelEventoDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblNivelEventoDef");
                }
            });

            Datos_TblEstadosDef = datos.TblEstadosDef;
            CargarListaLookup("/api/Estados/ConsultarNew?valida_permiso=false", "txtCRM_TblEstadosDef", "", "IntIdEstado", "StrDescripcion");
            $("#txtCRM_TblEstadosDef").dxLookup({
                label: "Estado",
                tabIndex: 10532896,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblEstadosDef,
                onContentReady: function (data) {
                    Datos_TblEstadosDef = datos.TblEstadosDef;
                },
                onValueChanged: function (e) {
                    Datos_TblEstadosDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblEstadosDef");
                }
            });

            Datos_TblReferenciasDef = datos.TblReferenciasDef;
            CargarListaLookup("/api/Referencias/ObtenerLista?valida_permiso=false", "txtCRM_TblReferenciasDef", "", "StrIdReferencia", "StrDescripcion");
            $("#txtCRM_TblReferenciasDef").dxLookup({
                label: "Referencia",
                tabIndex: 10532897,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblReferenciasDef,
                onContentReady: function (data) {
                    Datos_TblReferenciasDef = datos.TblReferenciasDef;
                },
                onValueChanged: function (e) {
                    Datos_TblReferenciasDef = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblReferenciasDef");
                }
            });

            Datos_TblEstadosCierre = datos.TblEstadosCierre;
            CargarListaLookup("/api/Estados/ConsultarNew?valida_permiso=false", "txtCRM_TblEstadosCierre", "", "IntIdEstado", "StrDescripcion");
            $("#txtCRM_TblEstadosCierre").dxLookup({
                label: "Estado Caso",
                tabIndex: 10532898,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblEstadosCierre,
                onContentReady: function (data) {
                    Datos_TblEstadosCierre = datos.TblEstadosCierre;
                },
                onValueChanged: function (e) {
                    Datos_TblEstadosCierre = e.value;
                    TeclaEnterParametrosGenerales("txtCRM_TblEstadosCierre");
                }
            });

            $("#PG_DireccionDef").dxTextBox({ disabled: true });
            $("#PG_DireccionDef").dxTextBox({ value: datos.StrTerDireccionDef });
            setTimeout(function () {
                $("#PG_DireccionDef").dxTextBox({ disabled: true });
            }, 1400);

            Bloquear_PG_CodPostalDIANDef();
            Set_PG_CodPostalDIANDef(datos.StrTerCodPostalDef);
            setTimeout(function () {
                Bloquear_PG_CodPostalDIANDef();
            }, 1400);

            $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            $("#txtPG_EmailFE").dxTextBox({ value: datos.StrTerMailDef });
            setTimeout(function () {
                $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            }, 1400);


            //***********************************
            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({
                text: 'Requerido?',
                value: datos.IntTerDireccionDef,
                tabIndex: 105328007,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_PGIntTerDireccionDef = data.value;
                },
                onContentReady: function (data) {
                    Datos_PGIntTerDireccionDef = datos.IntTerDireccionDef;
                    $('#TxtParametrosGenerales_IntTerDireccionDef').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerDireccionDef");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({
                text: 'Requerido?',
                value: datos.IntTerCodPostalDef,
                tabIndex: 105328009,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_PGIntTerCodPostalDef = data.value;
                },
                onContentReady: function (data) {
                    Datos_PGIntTerCodPostalDef = datos.IntTerCodPostalDef;
                    $('#TxtParametrosGenerales_IntTerCodPostalDef').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerCodPostalDef");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({
                text: 'Requerido?',
                value: datos.IntTerTelefonoDef,
                tabIndex: 105328005,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_PGIntTerTelefonoDef = data.value;
                },
                onContentReady: function (data) {
                    Datos_PGIntTerTelefonoDef = datos.IntTerTelefonoDef;
                    $('#TxtParametrosGenerales_IntTerTelefonoDef').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerTelefonoDef");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({
                text: 'Requerido?',
                value: datos.IntTerMailDef,
                tabIndex: 105328011,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_PGIntTerMailDef = data.value;
                },
                onContentReady: function (data) {
                    Datos_PGIntTerMailDef = datos.IntTerMailDef;
                    $('#TxtParametrosGenerales_IntTerMailDef').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerMailDef");
                        }
                    });
                }
            });

            Datos_TblTercerosDef = datos.TblTercerosDef;
            CargarListaLookup("/api/Terceros/ConsultarNew?valida_permiso=false", "PG_TerceroDef", "", "StrIdTercero", "StrNombre");
            $("#PG_TerceroDef").dxLookup({
                label: "Tercero",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.TblTercerosDef,
                onContentReady: function (data) {
                    Datos_TblTercerosDef = datos.TblTercerosDef;
                },
                onValueChanged: function (e) {
                    Datos_TblTercerosDef = e.value;
                    TeclaEnterParametrosGenerales("PG_TerceroDef");
                }
            });

            Datos_IntTipoPersonaDef = datos.IntTipoPersonaDef;
            CargarListaLookup("/api/DatosFijos/TipoPersonaNew/", "PG_TipoPersonaDef", "", "Codigo", "Descripcion");
            $("#PG_TipoPersonaDef").dxLookup({
                label: "Tipo Persona",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntTipoPersonaDef.toString(),
                onContentReady: function (data) {
                    Datos_IntTipoPersonaDef = datos.IntTipoPersonaDef;
                },
                onValueChanged: function (e) {
                    Datos_IntTipoPersonaDef = e.value;
                    TeclaEnterParametrosGenerales("PG_TerceroDef");
                },
            });


            Datos_IntRegimenDef = datos.IntRegimenDef;
            CargarListaLookup("/api/RegimenVentas/ConsultarNew?valida_permiso=false", "PG_RegimenDef", "", "IntIdRegimen", "StrDescripcion");
            $("#PG_RegimenDef").dxLookup({
                label: "Régimen",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntRegimenDef,
                onContentReady: function (data) {
                    Datos_IntRegimenDef = datos.IntRegimenDef;
                },
                onValueChanged: function (e) {
                    Datos_IntRegimenDef = e.value;
                    TeclaEnterParametrosGenerales("PG_TerceroDef");
                },
            });

            //***********************************

            //}

            //Campos Pestaña Contable
            //if (sessionStorage.getItem("AplicacionCodigo") == 24) {

            //$("#tabs_parametros_Contable").show();

            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({
                text: 'Contabilización en Línea',
                value: datos.IntInterfazLinea,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInterfazLinea = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInterfazLinea = datos.IntInterfazLinea;
                    $('#TxtPrm_Contable_IntInterfazLinea').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_Contable_IntInterfazLinea");
                        }
                    });
                }
            });

            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({
                text: 'Cuadra Documentos',
                value: datos.IntConCuadra,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntConCuadra = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntConCuadra = datos.IntConCuadra;
                    $('#TxtPrm_Contable_IntConCuadra').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_Contable_IntConCuadra");
                        }
                    });
                }
            });

            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({
                text: 'Descuadre Interfaz',
                value: datos.IntDescuadreInterfaz,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntDescuadreInterfaz = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDescuadreInterfaz = datos.IntDescuadreInterfaz;
                    $('#TxtPrm_Contable_IntDescuadreInterfaz').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_Contable_IntDescuadreInterfaz");
                        }
                    });
                }
            });

            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({
                label: "Decimales",
                name: "TxtPrm_Contable_IntDecimalesCon",
                accessKey: "TxtPrm_Contable_IntDecimalesCon",
                showSpinButtons: true,
                min: 0,
                max: 10,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesCon,
                onValueChanged: function (data) {
                    Datos_IntDecimalesCon = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesCon = datos.IntDecimalesCon;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Contable_IntDecimalesCon");
                    }
                }
            });

            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({
                label: "Formato",
                name: "TxtPrm_Contable_StrFormatoValorContable",
                accessKey: "TxtPrm_Contable_StrFormatoValorContable",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                tabIndex: 1053235,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoValorContable,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoValorContable = "n0";
                    } else {
                        Datos_StrFormatoValorContable = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValorContable = datos.StrFormatoValorContable;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Contable_StrFormatoValorContable");
                    }
                }
            });

            Datos_IntFormatoDocumentoCon = datos.IntFormatoDocumentoCon;
            CargarListaLookup("/api/FormatosNet/ConsultarNew?codigo=*&tipo=4&valida_permiso=false", "TxtPrm_Contable_IntFormatoDocumentoCon", "Formato de impresion", "IntIdFormato", "StrNombre", 1053236);
            $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({
                label: "Formato de impresión",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: false,
                },
                disabled: true,
                value: datos.IntFormatoDocumentoCon,
                onContentReady: function (data) {
                    Datos_IntFormatoDocumentoCon = datos.IntFormatoDocumentoCon;
                },
                onValueChanged: function (e) {
                    Datos_IntFormatoDocumentoCon = e.value;
                    TeclaEnterParametrosGenerales("TxtPrm_Contable_IntFormatoDocumentoCon");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtPrm_Contable_IntFormatoDocumentoCon");
                }
            });


            //SrvFormatosNet.ConsultarSinPermiso("*", "4").then(function (data) {
            //    //Actualiza_Maestro_ContableIntFormatoDocumentoCon(data);
            //    //Bloquear_ContableIntFormatoDocumentoCon();
            //    $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ disabled: true });
            //    $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ value: datos.IntFormatoDocumentoCon });
            //    //Set_ContableIntFormatoDocumentoCon(datos.IntFormatoDocumentoCon);

            //    //setTimeout(function () {
            //    //    //Bloquear_ContableIntFormatoDocumentoCon();
            //    //    $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ disabled: true });
            //    //}, 1400);
            //});

            //Campos combo tabla de pestaña Defecto
            //SE COMENTA YA QUE COMO NO VALIDA APLICATIVO NO ES NECESARIO REPETIR
            //Bloquear_PG_TipoTercero();
            //Set_PG_TipoTercero(datos.TblTiposTerceroDef);
            //setTimeout(function () {
            //    Bloquear_PG_TipoTercero();
            //}, 1400);

            //Bloquear_PG_Vendedor();
            //Set_PG_Vendedor(datos.TblVendedoresDef);
            //setTimeout(function () {
            //    Bloquear_PG_Vendedor();
            //}, 1400);

            //Bloquear_PG_Ciudad();
            //Set_PG_Ciudad(datos.TblCiudadesDef);
            //setTimeout(function () {
            //    Bloquear_PG_Ciudad();
            //}, 1400);

            //Bloquear_PG_Sector();
            //Set_PG_Sector(datos.TblSectoresDef);
            //setTimeout(function () {
            //    Bloquear_PG_Sector();
            //}, 1400);

            //Bloquear_PG_Barrio();
            //Set_PG_Barrio(datos.TblBarriosDef);
            //setTimeout(function () {
            //    Bloquear_PG_Barrio();
            //}, 1400);

            //Bloquear_PG_Entidad();
            //Set_PG_Entidad(datos.TblEntidadesDef);
            //setTimeout(function () {
            //    Bloquear_PG_Entidad();
            //}, 1400);

            //Bloquear_PG_Sucursal();
            //Set_PG_Sucursal(datos.TblSucursalesDef);
            //setTimeout(function () {
            //    Bloquear_PG_Sucursal();
            //}, 1400);

            //Bloquear_PG_TipoIdDefecto();
            //Set_PG_TipoIdDefecto(datos.StrTerTipoIdDef);
            //setTimeout(function () {
            //    Bloquear_PG_TipoIdDefecto();
            //}, 1400);

            //$("#PG_TelefonoDef").dxTextBox({ disabled: true });
            //$("#PG_TelefonoDef").dxTextBox({ value: datos.StrTerTelefonoDef });
            //setTimeout(function () {
            //    $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            //}, 1400);

            //Bloquear_PG_CCosto();
            //Set_PG_CCosto(datos.TblCCostoDef);
            //setTimeout(function () {
            //    Bloquear_PG_CCosto();
            //}, 1400);

            //Bloquear_PG_SubCCosto();
            //Set_PG_SubCCosto(datos.TblSubCCostoDef);
            //setTimeout(function () {
            //    Bloquear_PG_SubCCosto();
            //}, 1400);

            //Bloquear_PG_Linea();
            //Set_PG_Linea(datos.TblLineasDef);
            //setTimeout(function () {
            //    Bloquear_PG_Linea();
            //}, 1400);

            //Bloquear_PG_Grupo();
            //Set_PG_Grupo(datos.TblGruposDef);
            //setTimeout(function () {
            //    Bloquear_PG_Grupo();
            //}, 1400);

            //Bloquear_PG_Unidad();
            //Set_PG_Unidad(datos.TblUnidadesDef);
            //setTimeout(function () {
            //    Bloquear_PG_Unidad();
            //}, 1400);

            //Bloquear_PG_Tarifa();
            //Set_PG_Tarifa(datos.TblIvasDef);
            //setTimeout(function () {
            //    Bloquear_PG_Tarifa();
            //}, 1400);

            //$("#PG_DireccionDef").dxTextBox({ disabled: true });
            //$("#PG_DireccionDef").dxTextBox({ value: datos.StrTerDireccionDef });
            //setTimeout(function () {
            //    $("#PG_DireccionDef").dxTextBox({ disabled: true });
            //}, 1400);

            //Bloquear_PG_CodPostalDIANDef();
            //Set_PG_CodPostalDIANDef(datos.StrTerCodPostalDef);
            //setTimeout(function () {
            //    Bloquear_PG_CodPostalDIANDef();
            //}, 1400);

            //$("#txtPG_EmailFE").dxTextBox({ disabled: true });
            //$("#txtPG_EmailFE").dxTextBox({ value: datos.StrTerMailDef });
            //setTimeout(function () {
            //    $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            //}, 1400);

            //***********************************
            //$("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({
            //    text: 'Requerido?',
            //    value: datos.IntTerDireccionDef,
            //    tabIndex: 0,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_PGIntTerDireccionDef = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_PGIntTerDireccionDef = datos.IntTerDireccionDef;
            //        $('#TxtParametrosGenerales_IntTerDireccionDef').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerDireccionDef");
            //            }
            //        });
            //    }
            //});

            //$("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({
            //    text: 'Requerido?',
            //    value: datos.IntTerCodPostalDef,
            //    tabIndex: 0,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_PGIntTerCodPostalDef = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_PGIntTerCodPostalDef = datos.IntTerCodPostalDef;
            //        $('#TxtParametrosGenerales_IntTerCodPostalDef').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerCodPostalDef");
            //            }
            //        });
            //    }
            //});

            //$("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({
            //    text: 'Requerido?',
            //    value: datos.IntTerTelefonoDef,
            //    tabIndex: 231053200020,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_PGIntTerTelefonoDef = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_PGIntTerTelefonoDef = datos.IntTerTelefonoDef;
            //        $('#TxtParametrosGenerales_IntTerTelefonoDef').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerTelefonoDef");
            //            }
            //        });
            //    }
            //});

            //$("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({
            //    text: 'Requerido?',
            //    value: datos.IntTerMailDef,
            //    tabIndex: 0,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_PGIntTerMailDef = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_PGIntTerMailDef = datos.IntTerMailDef;
            //        $('#TxtParametrosGenerales_IntTerMailDef').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_IntTerMailDef");
            //            }
            //        });
            //    }
            //});

            //***********************************

            //}

            //Campos Pestaña Nómina
            //if (sessionStorage.getItem("AplicacionCodigo") == 25) {

            //$("#tabs_parametros_Nomina").show();
            //$("#tabs_parametros_Defecto").hide();

            //Campos Pestaña Nómina/General
            $("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({
                name: "TxtPrm_Nomina_IntInTerValo",
                accessKey: "TxtPrm_Nomina_IntInTerValo",
                items: datos_intervalo_nomina,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                value: datos_intervalo_nomina[SeleccionarItem(datos_intervalo_nomina, datos.IntInTerValo)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntInTerValo = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInTerValo = datos_intervalo_nomina[SeleccionarItem(datos_intervalo_nomina, datos.IntInTerValo)].Codigo;

                    $('#TxtPrm_Nomina_IntInTerValo').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtPrm_Nomina_IntInTerValo");
                        }
                    });
                },
            });

            $("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({
                label: "Periodos",
                name: "TxtPrm_Nomina_IntPeriodosNom",
                accessKey: "TxtPrm_Nomina_IntPeriodosNom",
                showSpinButtons: true,
                min: 0,
                //width: "40%",
                disabled: true,
                value: datos.IntPeriodosNom,
                onValueChanged: function (data) {
                    Datos_IntPeriodosNom = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPeriodosNom = datos.IntPeriodosNom;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Nomina_IntPeriodosNom");
                    }
                }
            });

            $("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({
                label: "Cantidad",
                name: "TxtPrm_Nomina_StrFormatoCantidadN",
                accessKey: "TxtPrm_Nomina_StrFormatoCantidadN",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                mode: "text",
                //width: "40%",
                disabled: true,
                value: datos.StrFormatoCantidadN,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoCantidadN = "n0";
                    } else {
                        Datos_StrFormatoCantidadN = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoCantidadN = datos.StrFormatoCantidadN;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Nomina_StrFormatoCantidadN");
                    }
                }
            });

            $("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({
                label: "Valor",
                name: "TxtPrm_Nomina_StrFormatoValorN",
                accessKey: "TxtPrm_Nomina_StrFormatoValorN",
                mask: 'nX',
                maskRules: { X: /[0-9]/ },
                tabIndex: 10532406,
                mode: "text",
                //width: "40%",
                disabled: true,
                value: datos.StrFormatoValorN,
                onValueChanged: function (data) {
                    if (data.value == '') {
                        data.component.option('value', 'n0');
                        Datos_StrFormatoValorN = "n0";
                    } else {
                        Datos_StrFormatoValorN = "n" + data.value;
                    }
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValorN = datos.StrFormatoValorN;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Nomina_StrFormatoValorN");
                    }
                }
            });

            $("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({
                label: "Decimales",
                name: "TxtPrm_Nomina_IntDecimalesNom",
                accessKey: "TxtPrm_Nomina_IntDecimalesNom",
                showSpinButtons: true,
                min: 0,
                max: 10,
                //width: "40%",
                disabled: true,
                tabIndex: 1053243,
                value: datos.IntDecimalesNom,
                onValueChanged: function (data) {
                    Datos_IntDecimalesNom = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesNom = datos.IntDecimalesNom;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtPrm_Nomina_IntDecimalesNom");
                    }
                }
            });

            SrvFormatosNet.ConsultarSinPermiso("*", "5").then(function (data) {
                //Actualiza_Maestro_NominaIntFormatoDocumentoNom(data);
                Bloquear_NominaIntFormatoDocumentoNom();
                Set_NominaIntFormatoDocumentoNom(datos.IntFormatoDocumentoNom);

                setTimeout(function () {
                    Bloquear_NominaIntFormatoDocumentoNom();
                }, 1400);
            });

            //Campos Pestaña Nómina/Conceptos
            Datos_StrConceptoApoyoSostenimiento = datos.StrConceptoApoyoSostenimiento;
            CargarListaLookup("/api/ConceptosNom/ConsultarNew?valida_permiso=false", "TxtPrm_Nomina_StrConceptoApoyoSostenimiento", "Apoyo Sostenimiento", "StrIdConcepto", "StrDescripcion", 10532422);
            $("#TxtPrm_Nomina_StrConceptoApoyoSostenimiento").dxLookup({
                label: "Apoyo Sostenimiento",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: false,
                },
                disabled: true,
                value: datos.StrConceptoApoyoSostenimiento,
                onContentReady: function (data) {
                    Datos_StrConceptoApoyoSostenimiento = datos.StrConceptoApoyoSostenimiento;
                },
                onValueChanged: function (e) {
                    Datos_StrConceptoApoyoSostenimiento = e.value;
                    TeclaEnterParametrosGenerales("TxtPrm_Nomina_StrConceptoApoyoSostenimiento");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtPrm_Nomina_StrConceptoApoyoSostenimiento");
                }
            });

            SrvConceptosNom.ObtenerSinPermiso().then(function (data) {

                //Actualiza_Maestro_NominaStrConceptoBasico(data);
                Bloquear_NominaStrConceptoBasico();
                Set_NominaStrConceptoBasico(datos.StrConceptoBasico);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoBasico();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoBasicoTurno(data);
                Bloquear_NominaStrConceptoBasicoTurno();
                Set_NominaStrConceptoBasicoTurno(datos.StrConceptoBasicoTurno);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoBasicoTurno();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasOD(data);
                Bloquear_NominaStrCHorasOD();
                Set_NominaStrCHorasOD(datos.StrCHorasOd);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasOD();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasON(data);
                Bloquear_NominaStrCHorasON();
                Set_NominaStrCHorasON(datos.StrCHorasON);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasON();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasFD(data);
                Bloquear_NominaStrCHorasFD();
                Set_NominaStrCHorasFD(datos.StrCHorasFD);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasFD();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasFN(data);
                Bloquear_NominaStrCHorasFN();
                Set_NominaStrCHorasFN(datos.StrCHorasFN);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasFN();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasED(data);
                Bloquear_NominaStrCHorasED();
                Set_NominaStrCHorasED(datos.StrCHorasED);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasED();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasEN(data);
                Bloquear_NominaStrCHorasEN();
                Set_NominaStrCHorasEN(datos.StrCHorasEN);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasEN();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasEFD(data);
                Bloquear_NominaStrCHorasEFD();
                Set_NominaStrCHorasEFD(datos.StrCHorasEFD);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasEFD();
                }, 1400);

                //Actualiza_Maestro_NominaStrCHorasEFN(data);
                Bloquear_NominaStrCHorasEFN();
                Set_NominaStrCHorasEFN(datos.StrCHorasEFN);
                setTimeout(function () {
                    Bloquear_NominaStrCHorasEFN();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoCesantias(data);
                Bloquear_NominaStrConceptoCesantias();
                Set_NominaStrConceptoCesantias(datos.StrConceptoCesantias);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoCesantias();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoIntCesantias(data);
                Bloquear_NominaStrConceptoIntCesantias();
                Set_NominaStrConceptoIntCesantias(datos.StrConceptoIntCesantias);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoIntCesantias();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoPrima(data);
                Bloquear_NominaStrConceptoPrima();
                Set_NominaStrConceptoPrima(datos.StrConceptoPrima);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoPrima();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoVacaciones(data);
                Bloquear_NominaStrConceptoVacaciones();
                Set_NominaStrConceptoVacaciones(datos.StrConceptoVacaciones);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoVacaciones();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoVacacionesCom(data);
                Bloquear_NominaStrConceptoVacacionesCom();
                Set_NominaStrConceptoVacacionesCom(datos.StrConceptoVacacionesCom);
                setTimeout(function () {
                    Bloquear_NominaStrConceptoVacacionesCom();
                }, 1400);

                //Actualiza_Maestro_NominaStrConceptoApoyoSostenimiento(data);
                //Bloquear_NominaStrConceptoApoyoSostenimiento();
                //Set_NominaStrConceptoApoyoSostenimiento(datos.StrConceptoApoyoSostenimiento);
                //setTimeout(function () {
                //    Bloquear_NominaStrConceptoApoyoSostenimiento();
                //}, 1400);
            });
            //}

            //Campos Pestaña Pos
            //if (sessionStorage.getItem("AplicacionCodigo") == 26) {

            //$("#tabs_parametros_Pos").show();
            //$("#tabs_parametros_Params").show();

            //ConsultarPendientes(true)

            $("#TxtParametrosGenerales_Pos_IntMostrarBanco").dxCheckBox({
                text: 'Bancos en Forma de Pago',
                value: datos.IntMostrarBanco,
                tabIndex: 1053252,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntMostrarBanco = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntMostrarBanco = datos.IntMostrarBanco;
                    $('#TxtParametrosGenerales_Pos_IntMostrarBanco').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntMostrarBanco");
                        }
                    });
                }
            });

            //$("#TxtParametrosGenerales_Pos_IntModificaFPago").dxCheckBox({
            //    text: 'Modificar Forma de Pago',
            //    value: datos.IntModificaFPago,
            //    tabIndex: 1053253,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_IntModificaFPago = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntModificaFPago = datos.IntModificaFPago;
            //        $('#TxtParametrosGenerales_Pos_IntModificaFPago').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntModificaFPago");
            //            }
            //        });
            //    }
            //});

            $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({
                text: 'Crea Maestro desde Doc',
                value: datos.IntCreaMaestroPV,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntCreaMaestroPV = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntCreaMaestroPV = datos.IntCreaMaestroPV;
                    $('#TxtParametrosGenerales_Pos_IntCreaMaestroPV').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntCreaMaestroPV");
                        }
                    });
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntConcatenaNombreTercero").dxCheckBox({
                text: '**Concatena Nombre**',
                value: datos.IntConcatenaNombreTercero,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntConcatenaNombreTercero = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntConcatenaNombreTercero = datos.IntConcatenaNombreTercero;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntSeguridadEnCampos").dxCheckBox({
                text: '**Seguridad en Campos**',
                value: datos.IntSeguridadEnCampos,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntSeguridadEnCampos = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntSeguridadEnCampos = datos.IntSeguridadEnCampos;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_BitConsultaInactivos").dxCheckBox({
                text: '**Consulta Inactivos**',
                value: datos.BitConsultaInactivos,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_BitConsultaInactivos = data.value;
                },
                onContentReady: function (data) {
                    Datos_BitConsultaInactivos = datos.BitConsultaInactivos;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCero").dxCheckBox({
                text: '**Permite Dato Cero (0) Doc**',
                value: datos.IntPermiteDatoCero,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPermiteDatoCero = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPermiteDatoCero = datos.IntPermiteDatoCero;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCeroTbl").dxCheckBox({
                text: '**Permite Dato Cero (0) Maestros**',
                value: datos.IntPermiteDatoCeroTbl,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntPermiteDatoCeroTbl = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntPermiteDatoCeroTbl = datos.IntPermiteDatoCeroTbl;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_BitMaximizaConsulta").dxCheckBox({
                text: '**Maximiza Consulta**',
                value: datos.BitMaximizaConsulta,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_BitMaximizaConsulta = data.value;
                },
                onContentReady: function (data) {
                    Datos_BitMaximizaConsulta = datos.BitMaximizaConsulta;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntProcesosAdm").dxCheckBox({
                text: '**Procesos**',
                value: datos.IntProcesosAdm,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntProcesosAdm = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntProcesosAdm = datos.IntProcesosAdm;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntImagenes").dxCheckBox({
                text: '**Almacena Imagen**',
                value: datos.IntImagenes,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntImagenes = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntImagenes = datos.IntImagenes;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_bitEliminaAuditoria").dxCheckBox({
                text: '**Administrar Auditoria**',
                value: datos.bitEliminaAuditoria,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_bitEliminaAuditoria = data.value;
                },
                onContentReady: function (data) {
                    Datos_bitEliminaAuditoria = datos.bitEliminaAuditoria;
                }
            });

            Datos_intMesesEliminacionAu = datos.IntMesesEliminacionAu
            $("#txtParametrosGenerales_GenMaestros_intMesesEliminacionAu").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: datos_ParGen_intMesesEliminacionAu
                }),
                valueExpr: "Codigo",
                displayExpr: "Descripcion",
                value: datos.IntMesesEliminacionAu,
                disabled: true,
                width: 50,
                searchEnabled: false,
                cancelButtonText: 'X',
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: false
                },
                onValueChanged: function (data) {
                    Datos_intMesesEliminacionAu = data.value;
                },
                onContentReady: function (data) {
                    Datos_intMesesEliminacionAu = datos.IntMesesEliminacionAu;
                }
            });

            $("#TxtParametrosGenerales_General_IntTiempoTareas").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntTiempoTareas",
                label: "**Tiempo Tareas**",
                accessKey: "TxtParametrosGenerales_General_IntTiempoTareas",
                showSpinButtons: true,
                min: 0,
                width: 150,
                disabled: true,
                value: datos.IntTiempoTareas,
                onValueChanged: function (data) {
                    Datos_IntTiempoTareas = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTiempoTareas = datos.IntTiempoTareas;
                }
            });

            $("#TxtParametrosGenerales_General_IntDiasCopia").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntDiasCopia",
                label: "**Días Copias**",
                accessKey: "TxtParametrosGenerales_General_IntDiasCopia",
                showSpinButtons: true,
                min: 0,
                width: 150,
                disabled: true,
                value: datos.IntDiasCopia,
                onValueChanged: function (data) {
                    Datos_IntDiasCopia = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDiasCopia = datos.IntDiasCopia;
                }
            });

            $("#TxtParametrosGenerales_General_IntGridAltoTit").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntGridAltoTit",
                label: "**Título**",
                accessKey: "TxtParametrosGenerales_General_IntGridAltoTit",
                showSpinButtons: true,
                min: 0,
                width: 150,
                disabled: true,
                value: datos.IntGridAltoTit,
                onValueChanged: function (data) {
                    Datos_IntGridAltoTit = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntGridAltoTit = datos.IntGridAltoTit;
                }
            });

            $("#TxtParametrosGenerales_General_IntGridAltoFila").dxNumberBox({
                name: "TxtParametrosGenerales_General_IntGridAltoFila",
                label: "**Filas**",
                accessKey: "TxtParametrosGenerales_General_IntGridAltoFila",
                showSpinButtons: true,
                min: 0,
                width: 150,
                disabled: true,
                value: datos.IntGridAltoFila,
                onValueChanged: function (data) {
                    Datos_IntGridAltoFila = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntGridAltoFila = datos.IntGridAltoFila;
                }
            });

            $("#TxtParametrosGenerales_GenMaestros_IntGridAltoAnchar").dxCheckBox({
                text: '**Auto Ancho**',
                value: datos.IntGridAltoAnchar,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntGridAltoAnchar = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntGridAltoAnchar = datos.IntGridAltoAnchar;
                }
            });

            //$("#TxtParametrosGenerales_GenMaestros_PhFacturaxInmueble").dxCheckBox({
            //    text: '**Factura por Inmueble Doc**',
            //    value: datos.PhFacturaxInmueble,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_PhFacturaxInmueble = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_PhFacturaxInmueble = datos.PhFacturaxInmueble;
            //    }
            //});

            //CargarListaLookupC("", "txtParametrosGenerales_Gen_IntPhTerceroAux", "", "ID", "Descripcion");
            //$("#txtParametrosGenerales_Gen_IntPhTerceroAux").dxLookup({
            //    label: "**Tercero Aux**",
            //    dataSource: new DevExpress.data.ArrayStore({
            //        key: "ID",
            //        data: datos_ParGen_IntPhTerceroAux
            //    }),
            //    value: datos.IntPhTerceroAux,
            //    displayExpr: "Descripcion",
            //    valueExpr: "ID",
            //    disabled: true,
            //    placeholder: '',
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //    },
            //    onValueChanged: function (data) {
            //        Datos_IntPhTerceroAux = data.value;
            //    },
            //});

            //$("#TxtParametrosGenerales_General_IntPhTiempoAsamblea").dxNumberBox({
            //    name: "TxtParametrosGenerales_General_IntPhTiempoAsamblea",
            //    label: "**Tiempo Asamblea**",
            //    accessKey: "TxtParametrosGenerales_General_IntPhTiempoAsamblea",
            //    showSpinButtons: true,
            //    min: 0,
            //    //width: "70%",
            //    disabled: true,
            //    value: datos.IntPhTiempoAsamblea,
            //    onValueChanged: function (data) {
            //        Datos_IntPhTiempoAsamblea = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntPhTiempoAsamblea = datos.IntPhTiempoAsamblea;
            //    }
            //});

            //$("#TxtParametrosGenerales_GenMaestros_IntSepararIntereses").dxCheckBox({
            //    text: '**Separar Intereses**',
            //    value: datos.IntSepararIntereses,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_IntSepararIntereses = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntSepararIntereses = datos.IntSepararIntereses;
            //    }
            //});

            //$("#TxtParametrosGenerales_GenMaestros_IntFacturaxIva").dxCheckBox({
            //    text: '**Factura por Tarifa de IVA**',
            //    value: datos.IntFacturaxIva,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_IntFacturaxIva = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntFacturaxIva = datos.IntFacturaxIva;
            //    }
            //});

            //CargarListaLookupC("", "txtParametrosGenerales_Gen_IntIncentivoModo", "", "ID", "Descripcion");
            //$("#txtParametrosGenerales_Gen_IntIncentivoModo").dxLookup({
            //    label: "**Modo**",
            //    dataSource: new DevExpress.data.ArrayStore({
            //        key: "ID",
            //        data: datos_ParGen_IntIncentivoModo
            //    }),
            //    value: datos.IntIncentivoModo,
            //    displayExpr: "Descripcion",
            //    valueExpr: "ID",
            //    disabled: true,
            //    placeholder: '',
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //    },
            //    onValueChanged: function (data) {
            //        Datos_IntIncentivoModo = data.value;
            //    },
            //});

            //$("#TxtParametros_IntIncentivoPorDia").dxNumberBox({
            //    label: "**% Día**",
            //    min: 0,
            //    max: 1,
            //    step: 0.01,
            //    disabled: true,
            //    value: datos.IntIncentivoPorDia,
            //    format: {
            //        type: "percent",
            //        precision: ptro_gen_porcentaje_decimales,
            //    },
            //    onValueChanged: function (data) {
            //        Datos_IntIncentivoPorDia = data.value;
            //    }
            //});

            //$("#TxtTransaccion_IntIncentivoPorFestivo").dxNumberBox({
            //    label: "**% Festivo**",
            //    min: 0,
            //    max: 1,
            //    step: 0.01,
            //    disabled: true,
            //    value: datos.IntIncentivoPorFestivo,
            //    format: {
            //        type: "percent",
            //        precision: ptro_gen_porcentaje_decimales,
            //    },
            //    tabIndex: 1018,
            //    onValueChanged: function (data) {
            //        Datos_IntIncentivoPorFestivo = data.value;
            //    }
            //});


            //$("#TxtParametrosGenerales_GenMaestros_IntOperacionIncentivo").dxCheckBox({
            //    text: '**Suma Incentivo**',
            //    value: datos.IntOperacionIncentivo,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_IntOperacionIncentivo = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntOperacionIncentivo = datos.IntOperacionIncentivo;
            //    }
            //});

            //CargarListaLookupC("/api/Productos/Obtener?valida_permiso=false", "TxtParametros_General_TblIncentivoProducto", "", "StrIdProducto", "StrDescripcion");
            //$("#TxtParametros_General_TblIncentivoProducto").dxLookup({
            //    label: "**Producto**",
            //    disabled: true,
            //    value: datos.TblIncentivoProducto,
            //    placeholder: '',
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //    },
            //    onValueChanged: function (e) {
            //        Datos_TblIncentivoProducto = e.value;
            //    },
            //});

            //$("#TxtParametrosGenerales_General_IntDecimalesVotos").dxNumberBox({
            //    name: "TxtParametrosGenerales_General_IntDecimalesVotos",
            //    label: "**Votos**",
            //    accessKey: "TxtParametrosGenerales_General_IntDecimalesVotos",
            //    showSpinButtons: true,
            //    min: 0,
            //    //width: "70%",
            //    disabled: true,
            //    value: datos.IntDecimalesVotos,
            //    onValueChanged: function (data) {
            //        Datos_IntDecimalesVotos = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntDecimalesVotos = datos.IntDecimalesVotos;
            //    }
            //});

            //CargarListaLookupC("", "txtParametrosGenerales_Gen_IntPh", "", "ID", "Descripcion");
            //$("#txtParametrosGenerales_Gen_IntPh").dxLookup({
            //    label: "**Personalización**",
            //    dataSource: new DevExpress.data.ArrayStore({
            //        key: "ID",
            //        data: datos_ParGen_IntPh
            //    }),
            //    value: datos.IntPh,
            //    displayExpr: "Descripcion",
            //    valueExpr: "ID",
            //    disabled: true,
            //    placeholder: '',
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //    },
            //    onValueChanged: function (data) {
            //        Datos_IntPh = data.value;
            //    },
            //});

            //$("#TxtParametrosGenerales_General_IntDecimalesEnsamble").dxNumberBox({
            //    name: "TxtParametrosGenerales_General_IntDecimalesEnsamble",
            //    label: "**Cantidad**",
            //    accessKey: "TxtParametrosGenerales_General_IntDecimalesEnsamble",
            //    showSpinButtons: true,
            //    min: 0,
            //    //width: "70%",
            //    disabled: true,
            //    value: datos.IntDecimalesEnsamble,
            //    onValueChanged: function (data) {
            //        Datos_IntDecimalesEnsamble = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntDecimalesEnsamble = datos.IntDecimalesEnsamble;
            //    }
            //});

            //$("#TxtParametrosGenerales_GenMaestros_IntInformacionXempresa").dxCheckBox({
            //    text: '**Información por Empresa**',
            //    value: datos.IntInformacionXempresa,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_IntInformacionXempresa = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_IntInformacionXempresa = datos.IntInformacionXempresa;
            //    }
            //});

            $("#TxtParametrosGenerales_Pos_IntTempxUsuario").dxCheckBox({
                text: 'Temporales por usuario',
                value: datos.IntTempxUsuario,
                tabIndex: 1053254,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntTempxUsuario = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntTempxUsuario = datos.IntTempxUsuario;
                    $('#TxtParametrosGenerales_Pos_IntTempxUsuario').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntTempxUsuario");
                        }
                    });
                }
            });

            //$("#TxtParametrosGenerales_Pos_BitAutoGuardarPos").dxCheckBox({
            //    text: 'Autoguardar Pos',
            //    value: datos.BitAutoGuardarPos,
            //    tabIndex: 1053256,
            //    disabled: true,
            //    onValueChanged: function (data) {
            //        if (data.value == true)
            //            data.value = 1;
            //        else
            //            data.value = 0;
            //        Datos_BitAutoGuardarPos = data.value;
            //    },
            //    onContentReady: function (data) {
            //        Datos_BitAutoGuardarPos = datos.BitAutoGuardarPos;
            //        $('#TxtParametrosGenerales_Pos_BitAutoGuardarPos').keydown(function (data) {
            //            if (data.keyCode == 13 || data.keyCode == 113) {
            //                TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_BitAutoGuardarPos");
            //            }
            //        });
            //    }
            //});

            $("#TxtParametrosGenerales_Pos_Parametro1").dxTextBox({
                label: "Parámetro 1",
                name: "TxtParametrosGenerales_Pos_Parametro1",
                accessKey: "TxtParametrosGenerales_Pos_Parametro1",
                tabIndex: 1053255,
                mode: "text",
                disabled: true,
                value: datos.StrPOSParametro1,
                onValueChanged: function (data) {
                    Datos_StrPOSParametro1 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrPOSParametro1 = datos.StrPOSParametro1;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_Parametro1");
                    }
                }
            });

            $("#TxtParametrosGenerales_Pos_Parametro2").dxTextBox({
                label: "Parámetro 2",
                name: "TxtParametrosGenerales_Pos_Parametro2",
                accessKey: "TxtParametrosGenerales_Pos_Parametro2",
                tabIndex: 10532801,
                mode: "text",
                disabled: true,
                value: datos.StrPOSParametro2,
                onValueChanged: function (data) {
                    Datos_StrPOSParametro2 = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrPOSParametro2 = datos.StrPOSParametro2;
                }, onKeyDown: function (data) {
                    if (data.event.key == "Enter") {
                        TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_Parametro2");
                    }
                }
            });

            Datos_IntFormatoRetiroPos = datos.IntFormatoRetiroPos
            CargarListaLookup("api/FormatosNet/ConsultarTipoNew?tipo=12", "TxtParametrosGenerales_Pos_Formato", "", "IntIdFormato", "StrNombre", 0);
            $("#TxtParametrosGenerales_Pos_Formato").dxLookup({
                label: "Formato",
                tabIndex: sessionStorage.getItem("AplicacionCodigo") == 26 && $rootScope.Edicion == 1 ? 10532171 : 10532423,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntFormatoRetiroPos,
                onContentReady: function (data) {
                    Datos_IntFormatoRetiroPos = datos.IntFormatoRetiroPos;
                },
                onValueChanged: function (data) {
                    Datos_IntFormatoRetiroPos = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_Formato");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_Formato");
                }
            });

            // ---- Balanzas
            //Puerto
            Datos_IntPBalanza = datos.IntPBalanza
            CargarListaLookup("", "TxtParametrosGenerales_Pos_IntPBalanza", "", "Codigo", "Descripcion", 10532173);
            $("#TxtParametrosGenerales_Pos_IntPBalanza").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: ListaPuertosBalanzas
                }),
                accessKey: "TxtParametrosGenerales_Pos_IntPBalanza",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                label: "Puerto",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntPBalanza,
                onContentReady: function (data) {
                    Datos_IntPBalanza = datos.IntPBalanza;
                },
                onValueChanged: function (data) {
                    Datos_IntPBalanza = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanza");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanza");
                }
            });

            //Bits / Seg
            Datos_IntPBalanzaBs = datos.IntPBalanzaBS
            CargarListaLookup("", "TxtParametrosGenerales_Pos_IntPBalanzaBs", "", "Codigo", "Descripcion", 10532174);
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBs").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: ListaBitsBalanzas
                }),
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                label: "Bits/Seg",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntPBalanzaBS,
                itemTemplate: function (datos) {
                    try {
                        return datos.Descripcion;
                    } catch (e) { }
                },
                onContentReady: function (data) {
                    Datos_IntPBalanzaBs = datos.IntPBalanzaBS;
                },
                onValueChanged: function (data) {
                    Datos_IntPBalanzaBs = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBs");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBs");
                }
            });

            //Bits datos
            Datos_IntPBalanzaBDatos = datos.IntPBalanzaBDatos
            CargarListaLookup("", "TxtParametrosGenerales_Pos_IntPBalanzaBDatos", "", "Codigo", "Descripcion", 10532175);
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBDatos").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: ListaBitDatosBalanzas
                }),
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                label: "Bits de datos",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntPBalanzaBDatos,
                itemTemplate: function (datos) {
                    try {
                        return datos.Descripcion;
                    } catch (e) { }
                },
                onContentReady: function (data) {
                    Datos_IntPBalanzaBDatos = datos.IntPBalanzaBDatos;
                },
                onValueChanged: function (data) {
                    Datos_IntPBalanzaBDatos = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBDatos");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBDatos");
                }
            });

            //Paridad
            Datos_IntPBalanzaParidad = datos.IntPBalanzaParidad
            CargarListaLookup("", "TxtParametrosGenerales_Pos_IntPBalanzaParidad", "", "Codigo", "Descripcion", 10532176);
            $("#TxtParametrosGenerales_Pos_IntPBalanzaParidad").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: ListaParidadBalanzas
                }),
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                label: "Paridad",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntPBalanzaParidad,
                onContentReady: function (data) {
                    Datos_IntPBalanzaParidad = datos.IntPBalanzaParidad;
                },
                onValueChanged: function (data) {
                    Datos_IntPBalanzaParidad = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaParidad");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaParidad");
                }
            });


            //Bit de parada
            Datos_IntPBalanzaBParada = datos.IntPBalanzaBParada
            CargarListaLookup("", "TxtParametrosGenerales_Pos_IntPBalanzaBParada", "", "Codigo", "Descripcion", 10532177);
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBParada").dxLookup({
                dataSource: new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: ListaBitParadaBalanzas
                }),
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                label: "Bit de parada",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                disabled: true,
                value: datos.IntPBalanzaBParada,
                itemTemplate: function (datos) {
                    try {
                        return datos.Descripcion;
                    } catch (e) { }
                },
                onContentReady: function (data) {
                    Datos_IntPBalanzaBParada = datos.IntPBalanzaBParada;
                },
                onValueChanged: function (data) {
                    Datos_IntPBalanzaBParada = data.value;
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBParada");
                },
                onClosed: function (e) {
                    TeclaEnterParametrosGenerales("TxtParametrosGenerales_Pos_IntPBalanzaBParada");
                }
            });

            //}

            //Validar Permiso de Edición para Habilitar Campos y Botón

            //BOTONES FORMULARIO
            $("#BtnGuardar").dxButton({
                icon: 'save',
                text: "Guardar",
                type: "default",
                visible: false,
                validationGroup: GrupoValidarParametrosGenerales,
                onClick: function (e) {

                    var result = e.validationGroup.validate();
                    if (result.isValid) {
                        GuardarParametros();

                        $("#ParametrosGeneralesCorreos").dxDataGrid("instance").saveEditData();

                        $("#gridParametrosGeneralesPlantillas").dxDataGrid("instance").saveEditData();

                        $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid("instance").saveEditData();
                    } else {
                        abrirModal("modal_paramgenerales_validacion");
                    }
                }
            });

            $("#BtnEditar").dxButton({
                icon: 'edit',
                text: "Editar",
                type: "default",
                visible: data.Editar,
                onClick: function (e) {

                    $("#txtPG_EmailFE").dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarParametrosGenerales,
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

                    var result = e.validationGroup.validate();
                    if (result.isValid) {
                        HabilitarCampos();
                    }
                }
            });
        }

        function HabilitarCampos() {
            TeclaEnterParametrosGenerales();
            funcion_formulario = "Editar";

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: false });
            $("#TxtPrm_General_StrFormatoIValor").dxTextBox({ disabled: false });
            $("#TxtPrm_General_StrFormatoICantidad").dxTextBox({ disabled: false });
            $("#TxtPrm_General_StrFormatoIPrecio").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_LogoEnInformes").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntPlantillaDefault").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntMargenSup").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntMargenInf").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntMargenIzq").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntMargenDer").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_BitAgrupaSeccion").dxCheckBox({ disabled: false });


            //Campos Pestaña Parametros
            //Parametros Columna Terceros
            $("#TxtParametrosGenerales_Params_StrTerceroDato0").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato3").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato4").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato5").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato6").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDato7").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDatoN1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroDatoN2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico3").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico4").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico5").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro3").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro4").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro5").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato0").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato1").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato2").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato3").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato4").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato5").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato6").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato7").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_BitTerceroConsultaDato1").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntMaestrosMemoria").dxCheckBox({ disabled: false });

            //Parametros Columna Productos
            $("#TxtParametrosGenerales_Params_StrParam1Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam2Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam3Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam4Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam5Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam6Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam7Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam8Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrParam9Producto").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam1ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam2ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam3ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam4ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam5ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam6ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam7ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam8ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntParam9ProductoAncho").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro3").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro4").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro5").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrProductoParametro6").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_BitProductoConsultaCodAlt").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntLabel1Doc").dxSelectBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntLabel2Doc").dxSelectBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntLabel3Doc").dxSelectBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrDocParametro1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntF4ListasDePrecio").dxCheckBox({ disabled: false });

            if (funcion_formulario == "Editar" && Datos_IntF4ListasDePrecio == 1) {
                $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ disabled: false });
                if (Datos_IntF4TodasListas == 0) {
                    $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: false });
                    $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: false });
                }
            };

            $("#TxtParametrosGenerales_Params_StrF8Dato1").dxSelectBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_StrF8Dato2").dxSelectBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntF8SoloBodega").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntF6TodasListas").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo").dxCheckBox({ disabled: false });

            //Campos Pestaña Administrativo
            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_ValidaCaso").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCRM_Parametro1").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_Parametro2").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCrm_MostrarTransDoc").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_MostrarFecVen").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_ModFechas").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_Fecha1").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_Fecha2").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_Fecha3").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCrm_Fecha4").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminCRM_DesFecha1").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_DesFecha2").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_DesFecha3").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_DesFecha4").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_Parametro3").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCRM_Parametro4").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminCrm_ColorEstado").dxSelectBox({ disabled: false });

            //Campos de Formato
            $("#TxtPrm_AdminFormato_StrCampo1").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminFormato_StrCampo2").dxTextBox({ disabled: false });

            /// HAPPGI PLUS EDICIÓN 1
            // Campos pestaña Administrativo/Inventarios
            $("#TxtParametrosGenerales_KardexPorDefecto").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_PrimeroEntradas").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Saldos").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_ValidaCosteoSalidas").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_CostoSaldoNegativo").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenInv_IntInvUbicacion").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Valuacion").dxRadioGroup({ disabled: false });
            $("#TxtParametrosGenerales_CostoBodega").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Costeo").dxRadioGroup({ disabled: false });
            $("#TxtParametrosGenerales_IncluyeDescuento").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_PorDivision").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_PrecioCosto").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_ActualizacionAutomatica").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Redondear").dxSelectBox({ disabled: false });
            //Nuevos campos edicion > 1
            $("#TxtParametrosGenerales_IntInventarioLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntInvTalla").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntInvColor").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_StrNombreLote").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrInvDesTalla").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrInvDesColor").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_IntFechaLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenInv_IntUbicacionLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenInv_IntUltUbicacionLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenInv_IntUsuarioLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenInv_IntPesoLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntCostoLote").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntFactorLote").dxCheckBox({ disabled: false });

            // Campos pestaña Administrativo/Cartera
            $("#TxtParametrosGenerales_CarteraFormaCxC").dxRadioGroup({ disabled: false });
            $("#TxtParametrosGenerales_CarteraFormaCxP").dxRadioGroup({ disabled: false });
            $("#TxtParametrosGenerales_ControlDias").dxRadioGroup({ disabled: false });
            $("#TxtParametrosGenerales_DiasBloqueo").dxNumberBox({ disabled: false });

            // Campos pestaña Administrativo/Documentos
            $("#TxtParametrosGenerales_IntDescLista").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_StrDescSerie").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrDescSerie1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrDescSerie2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrDescSerie3").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_StrIvaGeneral").dxLookup({ disabled: false });


            // Campos pestaña Administrativo/POS
            $("#TxtPrm_AdminPos_Banco").dxCheckBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos").dxLookup({ disabled: false });

            // Campos pestaña POS
            $("#TxtParametrosGenerales_Pos_IntMostrarBanco").dxCheckBox({ disabled: false });
            //$("#TxtParametrosGenerales_Pos_IntModificaFPago").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntConcatenaNombreTercero").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntSeguridadEnCampos").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_BitConsultaInactivos").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCero").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCeroTbl").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_BitMaximizaConsulta").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntProcesosAdm").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntImagenes").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_bitEliminaAuditoria").dxCheckBox({ disabled: true, value: true });
            $("#txtParametrosGenerales_GenMaestros_intMesesEliminacionAu").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_General_IntTiempoTareas").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntDiasCopia").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntGridAltoTit").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_General_IntGridAltoFila").dxNumberBox({ disabled: false });
            $("#TxtParametrosGenerales_GenMaestros_IntGridAltoAnchar").dxCheckBox({ disabled: false });
            //$("#TxtParametrosGenerales_GenMaestros_PhFacturaxInmueble").dxCheckBox({ disabled: false });
            //$("#txtParametrosGenerales_Gen_IntPhTerceroAux").dxLookup({ disabled: false });
            //$("#TxtParametrosGenerales_General_IntPhTiempoAsamblea").dxNumberBox({ disabled: false });
            //$("#TxtParametrosGenerales_GenMaestros_IntSepararIntereses").dxCheckBox({ disabled: false });
            //$("#TxtParametrosGenerales_GenMaestros_IntFacturaxIva").dxCheckBox({ disabled: false });
            //$("#txtParametrosGenerales_Gen_IntIncentivoModo").dxLookup({ disabled: false });
            //$("#TxtParametros_IntIncentivoPorDia").dxNumberBox({ disabled: false });
            //$("#TxtTransaccion_IntIncentivoPorFestivo").dxNumberBox({ disabled: false });
            //$("#TxtParametrosGenerales_GenMaestros_IntOperacionIncentivo").dxCheckBox({ disabled: false });
            //$("#TxtParametros_General_TblIncentivoProducto").dxLookup({ disabled: false });
            //$("#TxtParametrosGenerales_General_IntDecimalesVotos").dxNumberBox({ disabled: false });
            //$("#txtParametrosGenerales_Gen_IntPh").dxLookup({ disabled: false });
            //$("#TxtParametrosGenerales_General_IntDecimalesEnsamble").dxNumberBox({ disabled: false });
            //$("#TxtParametrosGenerales_GenMaestros_IntInformacionXempresa").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntTempxUsuario").dxCheckBox({ disabled: false });
            //$("#TxtParametrosGenerales_Pos_BitAutoGuardarPos").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_Pos_Parametro1").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Pos_Parametro2").dxTextBox({ disabled: false });
            $("#TxtParametrosGenerales_Pos_Formato").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntPBalanza").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBs").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBDatos").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaParidad").dxLookup({ disabled: false });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBParada").dxLookup({ disabled: false });


            //Campos Pestaña Contable
            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: false });
            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: false });
            $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ disabled: false });
            //Desbloquear_ContableIntFormatoDocumentoCon();
            //setTimeout(function () {
            //    //Desbloquear_ContableIntFormatoDocumentoCon();
            //    $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ disabled: false });
            //}, 1400);

            //Campos Pestaña Nómina/General
            $("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({ disabled: false });
            $("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({ disabled: false });
            $("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({ disabled: false });
            $("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({ disabled: false });
            $("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({ disabled: false });
            Desbloquear_NominaIntFormatoDocumentoNom();
            setTimeout(function () {
                Desbloquear_NominaIntFormatoDocumentoNom();
            }, 1400);

            //if (sessionStorage.getItem("AplicacionCodigo") == 25) {
            //Campos Pestaña Nómina/Conceptos
            Desbloquear_NominaStrConceptoBasico();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoBasico();
            }, 1400);

            Desbloquear_NominaStrConceptoBasicoTurno();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoBasicoTurno();
            }, 1400);

            Desbloquear_NominaStrCHorasOD();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasOD();
            }, 1400);

            Desbloquear_NominaStrCHorasON();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasON();
            }, 1400);

            Desbloquear_NominaStrCHorasFD();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasFD();
            }, 1400);

            Desbloquear_NominaStrCHorasFN();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasFN();
            }, 1400);

            Desbloquear_NominaStrCHorasED();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasED();
            }, 1400);

            Desbloquear_NominaStrCHorasEN();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasEN();
            }, 1400);

            Desbloquear_NominaStrCHorasEFD();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasEFD();
            }, 1400);

            Desbloquear_NominaStrCHorasEFN();
            setTimeout(function () {
                Desbloquear_NominaStrCHorasEFN();
            }, 1400);

            Desbloquear_NominaStrConceptoCesantias();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoCesantias();
            }, 1400);

            Desbloquear_NominaStrConceptoIntCesantias();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoIntCesantias();
            }, 1400);

            Desbloquear_NominaStrConceptoPrima();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoPrima();
            }, 1400);

            Desbloquear_NominaStrConceptoVacaciones();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoVacaciones();
            }, 1400);

            Desbloquear_NominaStrConceptoVacacionesCom();
            setTimeout(function () {
                Desbloquear_NominaStrConceptoVacacionesCom();
            }, 1400);

            $("#TxtPrm_Nomina_StrConceptoApoyoSostenimiento").dxLookup({ disabled: false });

            //Desbloquear_NominaStrConceptoApoyoSostenimiento();
            //setTimeout(function () {
            //    Desbloquear_NominaStrConceptoApoyoSostenimiento();
            //}, 1400);

            //} else if (sessionStorage.getItem("AplicacionCodigo") == 23) {
            //Desbloquear los campos de la pestaña Defecto
            Desbloquear_PG_TipoTercero();
            setTimeout(function () {
                Desbloquear_PG_TipoTercero();
            }, 1400);

            Desbloquear_PG_Vendedor();
            setTimeout(function () {
                Desbloquear_PG_Vendedor();
            }, 1400);

            Desbloquear_PG_Ciudad();
            setTimeout(function () {
                Desbloquear_PG_Ciudad();
            }, 1400);

            Desbloquear_PG_Sector();
            setTimeout(function () {
                Desbloquear_PG_Sector();
            }, 1400);

            Desbloquear_PG_Barrio();
            setTimeout(function () {
                Desbloquear_PG_Barrio();
            }, 1400);

            Desbloquear_PG_Entidad();
            setTimeout(function () {
                Desbloquear_PG_Entidad();
            }, 1400);

            Desbloquear_PG_Sucursal();
            setTimeout(function () {
                Desbloquear_PG_Sucursal();
            }, 1400);

            Desbloquear_PG_TipoIdDefecto();
            setTimeout(function () {
                Desbloquear_PG_TipoIdDefecto();
            }, 1400);

            $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CCosto();
            setTimeout(function () {
                Desbloquear_PG_CCosto();
            }, 1400);

            Desbloquear_PG_SubCCosto();
            setTimeout(function () {
                Desbloquear_PG_SubCCosto();
            }, 1400);

            Desbloquear_PG_Linea();
            setTimeout(function () {
                Desbloquear_PG_Linea();
            }, 1400);

            Desbloquear_PG_Grupo();
            setTimeout(function () {
                Desbloquear_PG_Grupo();
            }, 1400);

            Desbloquear_PG_Unidad();
            setTimeout(function () {
                Desbloquear_PG_Unidad();
            }, 1400);

            //Desbloquear_PG_Tarifa();
            //setTimeout(function () {
            //    Desbloquear_PG_Tarifa();
            //}, 1400);
            $("#txtPG_TarifaIva").dxLookup({ disabled: false });
            $("#txtCRM_TblActividadDef").dxLookup({ disabled: false });
            $("#txtCRM_TblCausasDef").dxLookup({ disabled: false });
            $("#txtCRM_TblDiagnosticosDef").dxLookup({ disabled: false });
            $("#txtCRM_TblTiposEventoDef").dxLookup({ disabled: false });
            $("#txtCRM_TblNivelEventoDef").dxLookup({ disabled: false });
            $("#txtCRM_TblEstadosDef").dxLookup({ disabled: false });
            $("#txtCRM_TblReferenciasDef").dxLookup({ disabled: false });
            $("#txtCRM_TblEstadosCierre").dxLookup({ disabled: false });
            $("#txtPG_FormasDePagoDef").dxLookup({ disabled: false });


            $("#PG_DireccionDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_DireccionDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CodPostalDIANDef();
            setTimeout(function () {
                Desbloquear_PG_CodPostalDIANDef();
            }, 1400);

            $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            }, 1400);

            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: false });

            //} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

            //Desbloquear los campos de la pestaña Defecto
            Desbloquear_PG_TipoTercero();
            setTimeout(function () {
                Desbloquear_PG_TipoTercero();
            }, 1400);

            Desbloquear_PG_Vendedor();
            setTimeout(function () {
                Desbloquear_PG_Vendedor();
            }, 1400);

            Desbloquear_PG_Ciudad();
            setTimeout(function () {
                Desbloquear_PG_Ciudad();
            }, 1400);

            Desbloquear_PG_Sector();
            setTimeout(function () {
                Desbloquear_PG_Sector();
            }, 1400);

            Desbloquear_PG_Barrio();
            setTimeout(function () {
                Desbloquear_PG_Barrio();
            }, 1400);

            Desbloquear_PG_Entidad();
            setTimeout(function () {
                Desbloquear_PG_Entidad();
            }, 1400);

            Desbloquear_PG_Sucursal();
            setTimeout(function () {
                Desbloquear_PG_Sucursal();
            }, 1400);

            Desbloquear_PG_TipoIdDefecto();
            setTimeout(function () {
                Desbloquear_PG_TipoIdDefecto();
            }, 1400);

            $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CCosto();
            setTimeout(function () {
                Desbloquear_PG_CCosto();
            }, 1400);

            Desbloquear_PG_SubCCosto();
            setTimeout(function () {
                Desbloquear_PG_SubCCosto();
            }, 1400);

            Desbloquear_PG_Linea();
            setTimeout(function () {
                Desbloquear_PG_Linea();
            }, 1400);

            Desbloquear_PG_Grupo();
            setTimeout(function () {
                Desbloquear_PG_Grupo();
            }, 1400);

            Desbloquear_PG_Unidad();
            setTimeout(function () {
                Desbloquear_PG_Unidad();
            }, 1400);

            //Desbloquear_PG_Tarifa();
            //setTimeout(function () {
            //    Desbloquear_PG_Tarifa();
            //}, 1400);
            $("#txtPG_TarifaIva").dxLookup({ disabled: false });

            $("#PG_DireccionDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_DireccionDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CodPostalDIANDef();
            setTimeout(function () {
                Desbloquear_PG_CodPostalDIANDef();
            }, 1400);

            $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            }, 1400);

            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: false });

            $("#PG_TipoPersonaDef").dxLookup({ disabled: false });
            setTimeout(function () {
                $("#PG_TipoPersonaDef").dxLookup({ disabled: false });
            }, 1400);

            $("#PG_TerceroDef").dxLookup({ disabled: false });
            setTimeout(function () {
                $("#PG_TerceroDef").dxLookup({ disabled: false });
            }, 1400);

            $("#PG_RegimenDef").dxLookup({ disabled: false });
            setTimeout(function () {
                $("#PG_RegimenDef").dxLookup({ disabled: false });
            }, 1400);


            //} else if (sessionStorage.getItem("AplicacionCodigo") == 26) {
            //Desbloquear los campos de la pestaña Defecto
            Desbloquear_PG_TipoTercero();
            setTimeout(function () {
                Desbloquear_PG_TipoTercero();
            }, 1400);

            Desbloquear_PG_Vendedor();
            setTimeout(function () {
                Desbloquear_PG_Vendedor();
            }, 1400);

            Desbloquear_PG_Ciudad();
            setTimeout(function () {
                Desbloquear_PG_Ciudad();
            }, 1400);

            Desbloquear_PG_Sector();
            setTimeout(function () {
                Desbloquear_PG_Sector();
            }, 1400);

            Desbloquear_PG_Barrio();
            setTimeout(function () {
                Desbloquear_PG_Barrio();
            }, 1400);

            Desbloquear_PG_Entidad();
            setTimeout(function () {
                Desbloquear_PG_Entidad();
            }, 1400);

            Desbloquear_PG_Sucursal();
            setTimeout(function () {
                Desbloquear_PG_Sucursal();
            }, 1400);

            Desbloquear_PG_TipoIdDefecto();
            setTimeout(function () {
                Desbloquear_PG_TipoIdDefecto();
            }, 1400);

            $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_TelefonoDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CCosto();
            setTimeout(function () {
                Desbloquear_PG_CCosto();
            }, 1400);

            Desbloquear_PG_SubCCosto();
            setTimeout(function () {
                Desbloquear_PG_SubCCosto();
            }, 1400);

            Desbloquear_PG_Linea();
            setTimeout(function () {
                Desbloquear_PG_Linea();
            }, 1400);

            Desbloquear_PG_Grupo();
            setTimeout(function () {
                Desbloquear_PG_Grupo();
            }, 1400);

            Desbloquear_PG_Unidad();
            setTimeout(function () {
                Desbloquear_PG_Unidad();
            }, 1400);

            //Desbloquear_PG_Tarifa();
            //setTimeout(function () {
            //    Desbloquear_PG_Tarifa();
            //}, 1400);
            $("#txtPG_TarifaIva").dxLookup({ disabled: false });

            $("#PG_DireccionDef").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#PG_DireccionDef").dxTextBox({ disabled: false });
            }, 1400);

            Desbloquear_PG_CodPostalDIANDef();
            setTimeout(function () {
                Desbloquear_PG_CodPostalDIANDef();
            }, 1400);

            $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            setTimeout(function () {
                $("#txtPG_EmailFE").dxTextBox({ disabled: false });
            }, 1400);

            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: false });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: false });

            //}

            //Grid pestaña Correos
            $("#ParametrosGeneralesCorreos").dxDataGrid({ disabled: false, });

            //Grid pestaña Plantillas
            $("#gridParametrosGeneralesPlantillas").dxDataGrid({ disabled: false, });

            //Grid pestaña Pos (Pendientes)
            $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid({ disabled: false, });

            $("#BtnGuardar").dxButton({ visible: true });
            $("#BtnEditar").dxButton({ visible: false });

        }

        function InhabilitarCampos(datos) {

            funcion_formulario = "Consultar";

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: true });
            $("#TxtPrm_General_StrFormatoIValor").dxTextBox({ disabled: true });
            $("#TxtPrm_General_StrFormatoICantidad").dxTextBox({ disabled: true });
            $("#TxtPrm_General_StrFormatoIPrecio").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_LogoEnInformes").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntPlantillaDefault").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntMargenSup").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntMargenInf").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntMargenIzq").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntMargenDer").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_BitAgrupaSeccion").dxCheckBox({ disabled: true });

            //Campos Pestaña Parametros
            //Parametros Columna Terceros
            $("#TxtParametrosGenerales_Params_StrTerceroDato0").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato3").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato4").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato5").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato6").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDato7").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDatoN1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroDatoN2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico3").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico4").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrNombreContactoTecnico5").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro3").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro4").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrTerceroParametro5").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato0").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato1").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato2").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato3").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato4").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato5").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato6").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDato7").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_BitTerceroConsultaDato1").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntMaestrosMemoria").dxCheckBox({ disabled: true });
            //Parametros Columna Productos
            $("#TxtParametrosGenerales_Params_StrParam1Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam2Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam3Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam4Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam5Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam6Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam7Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam8Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrParam9Producto").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam1ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam2ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam3ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam4ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam5ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam6ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam7ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam8ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntParam9ProductoAncho").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro3").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro4").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro5").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrProductoParametro6").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_BitProductoConsultaCodAlt").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntLabel1Doc").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntLabel2Doc").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntLabel3Doc").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrDocParametro1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntF4ListasDePrecio").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrF4Dato1").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrF4Dato2").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrF8Dato1").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_StrF8Dato2").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntF8SoloBodega").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntF6TodasListas").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo").dxCheckBox({ disabled: true });

            //Campos Pestaña Administrativo
            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_ValidaCaso").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCRM_Parametro1").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_Parametro2").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCrm_MostrarTransDoc").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_MostrarFecVen").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_ModFechas").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_Fecha1").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_Fecha2").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_Fecha3").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCrm_Fecha4").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminCRM_DesFecha1").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_DesFecha2").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_DesFecha3").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_DesFecha4").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_Parametro3").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCRM_Parametro4").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminCrm_ColorEstado").dxSelectBox({ disabled: true });

            //Campos de Formato
            $("#TxtPrm_AdminFormato_StrCampo1").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminFormato_StrCampo2").dxTextBox({ disabled: true });

            //if ($rootScope.Edicion >= 1) {

            /// HAPPGI PLUS EDICIÓN 1
            // Campos pestaña Administrativo

            $("#TxtParametrosGenerales_KardexPorDefecto").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_PrimeroEntradas").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Saldos").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_ValidaCosteoSalidas").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_CostoSaldoNegativo").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenInv_IntInvUbicacion").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Valuacion").dxRadioGroup({ disabled: true });
            $("#TxtParametrosGenerales_CostoBodega").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Costeo").dxRadioGroup({ disabled: true });
            $("#TxtParametrosGenerales_IncluyeDescuento").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_PorDivision").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_PrecioCosto").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_ActualizacionAutomatica").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Redondear").dxSelectBox({ disabled: true });
            $("#TxtParametrosGenerales_StrIvaGeneral").dxLookup({ disabled: true });

            //Nuevos campos edicion >1
            $("#TxtParametrosGenerales_IntInventarioLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntInvTalla").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntInvColor").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_StrNombreLote").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_StrInvDesTalla").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_StrInvDesColor").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_IntFechaLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenInv_IntUbicacionLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenInv_IntUltUbicacionLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenInv_IntUsuarioLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenInv_IntPesoLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntCostoLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntFactorLote").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntDescLista").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_StrDescSerie").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_StrDescSerie1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_StrDescSerie2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_StrDescSerie3").dxTextBox({ disabled: true });
            //Administrativo Cartera
            $("#TxtParametrosGenerales_CarteraFormaCxC").dxRadioGroup({ disabled: true });
            $("#TxtParametrosGenerales_CarteraFormaCxP").dxRadioGroup({ disabled: true });
            $("#TxtParametrosGenerales_ControlDias").dxRadioGroup({ disabled: true });
            $("#TxtParametrosGenerales_DiasBloqueo").dxNumberBox({ disabled: true });

            // Campos pestaña Administrativo - POS

            $("#TxtPrm_AdminPos_Banco").dxCheckBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos").dxLookup({ disabled: true });

            //}

            //Campos Pestaña Contable
            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: true });
            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: true });
            $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ disabled: true });
            //Bloquear_ContableIntFormatoDocumentoCon();

            //Campos Pestaña Nómina/General
            $("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({ disabled: true });
            $("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({ disabled: true });
            $("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({ disabled: true });
            $("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({ disabled: true });
            $("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({ disabled: true });
            Bloquear_NominaIntFormatoDocumentoNom();

            //Campos Pestaña Pos
            $("#TxtParametrosGenerales_Pos_IntMostrarBanco").dxCheckBox({ disabled: true });
            //$("#TxtParametrosGenerales_Pos_IntModificaFPago").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntConcatenaNombreTercero").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntSeguridadEnCampos").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_BitConsultaInactivos").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCero").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntPermiteDatoCeroTbl").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_BitMaximizaConsulta").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntProcesosAdm").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntImagenes").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_bitEliminaAuditoria").dxCheckBox({ disabled: true, value: true });
            $("#txtParametrosGenerales_GenMaestros_intMesesEliminacionAu").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_General_IntTiempoTareas").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntDiasCopia").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntGridAltoTit").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_General_IntGridAltoFila").dxNumberBox({ disabled: true });
            $("#TxtParametrosGenerales_GenMaestros_IntGridAltoAnchar").dxCheckBox({ disabled: true });
            //$("#TxtParametrosGenerales_GenMaestros_PhFacturaxInmueble").dxCheckBox({ disabled: true });
            //$("#txtParametrosGenerales_Gen_IntPhTerceroAux").dxLookup({ disabled: true });
            //$("#TxtParametrosGenerales_General_IntPhTiempoAsamblea").dxNumberBox({ disabled: true });
            //$("#TxtParametrosGenerales_GenMaestros_IntSepararIntereses").dxCheckBox({ disabled: true });
            //$("#TxtParametrosGenerales_GenMaestros_IntFacturaxIva").dxCheckBox({ disabled: true });
            //$("#txtParametrosGenerales_Gen_IntIncentivoModo").dxLookup({ disabled: true });
            //$("#TxtParametros_IntIncentivoPorDia").dxNumberBox({ disabled: true });
            //$("#TxtTransaccion_IntIncentivoPorFestivo").dxNumberBox({ disabled: true });
            //$("#TxtParametrosGenerales_GenMaestros_IntOperacionIncentivo").dxCheckBox({ disabled: true });
            //$("#TxtParametros_General_TblIncentivoProducto").dxLookup({ disabled: true });
            //$("#TxtParametrosGenerales_General_IntDecimalesVotos").dxNumberBox({ disabled: true });
            //$("#txtParametrosGenerales_Gen_IntPh").dxLookup({ disabled: true });
            //$("#TxtParametrosGenerales_General_IntDecimalesEnsamble").dxNumberBox({ disabled: true });
            //$("#TxtParametrosGenerales_GenMaestros_IntInformacionXempresa").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntTempxUsuario").dxCheckBox({ disabled: true });
            //$("#TxtParametrosGenerales_Pos_BitAutoGuardarPos").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_Pos_Parametro1").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Pos_Parametro2").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_Pos_Formato").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntPBalanza").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBs").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBDatos").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaParidad").dxLookup({ disabled: true });
            $("#TxtParametrosGenerales_Pos_IntPBalanzaBParada").dxLookup({ disabled: true });


            //if (sessionStorage.getItem("AplicacionCodigo") == 25) {
            //Campos Pestaña Nómina/Conceptos
            Bloquear_NominaStrConceptoBasico();
            Bloquear_NominaStrConceptoBasicoTurno();
            Bloquear_NominaStrCHorasOD();
            Bloquear_NominaStrCHorasON();
            Bloquear_NominaStrCHorasFD();
            Bloquear_NominaStrCHorasFN();
            Bloquear_NominaStrCHorasED();
            Bloquear_NominaStrCHorasEN();
            Bloquear_NominaStrCHorasEFD();
            Bloquear_NominaStrCHorasEFN();
            Bloquear_NominaStrConceptoCesantias();
            Bloquear_NominaStrConceptoIntCesantias();
            Bloquear_NominaStrConceptoPrima();
            Bloquear_NominaStrConceptoVacaciones();
            Bloquear_NominaStrConceptoVacacionesCom();
            $("#TxtPrm_Nomina_StrConceptoApoyoSostenimiento").dxLookup({ disabled: true });
            //Bloquear_NominaStrConceptoApoyoSostenimiento();

            //} else if (sessionStorage.getItem("AplicacionCodigo") == 23) {
            //Bloquear los campos de la pestaña Defecto
            Bloquear_PG_TipoTercero();
            Bloquear_PG_Vendedor();
            Bloquear_PG_Ciudad();
            Bloquear_PG_Sector();
            Bloquear_PG_Barrio();
            Bloquear_PG_Entidad();
            Bloquear_PG_Sucursal();
            Bloquear_PG_TipoIdDefecto();
            $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            Bloquear_PG_CCosto();
            Bloquear_PG_SubCCosto();
            Bloquear_PG_Linea();
            Bloquear_PG_Grupo();
            Bloquear_PG_Unidad();
            //Bloquear_PG_Tarifa();
            $("#txtPG_TarifaIva").dxLookup({ disabled: true });
            $("#txtCRM_TblActividadDef").dxLookup({ disabled: true });
            $("#txtCRM_TblCausasDef").dxLookup({ disabled: true });
            $("#txtCRM_TblDiagnosticosDef").dxLookup({ disabled: true });
            $("#txtCRM_TblTiposEventoDef").dxLookup({ disabled: true });
            $("#txtCRM_TblNivelEventoDef").dxLookup({ disabled: true });
            $("#txtCRM_TblEstadosDef").dxLookup({ disabled: true });
            $("#txtCRM_TblReferenciasDef").dxLookup({ disabled: true });
            $("#txtCRM_TblEstadosCierre").dxLookup({ disabled: true });
            $("#txtPG_FormasDePagoDef").dxLookup({ disabled: true });
            $("#PG_DireccionDef").dxTextBox({ disabled: true });
            Bloquear_PG_CodPostalDIANDef();
            $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: true });

            //} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

            //Bloquear los campos de la pestaña Defecto
            Bloquear_PG_TipoTercero();
            Bloquear_PG_Vendedor();
            Bloquear_PG_Ciudad();
            Bloquear_PG_Sector();
            Bloquear_PG_Barrio();
            Bloquear_PG_Entidad();
            Bloquear_PG_Sucursal();
            Bloquear_PG_TipoIdDefecto();
            $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            Bloquear_PG_CCosto();
            Bloquear_PG_SubCCosto();
            Bloquear_PG_Linea();
            Bloquear_PG_Grupo();
            Bloquear_PG_Unidad();
            //Bloquear_PG_Tarifa();
            $("#txtPG_TarifaIva").dxLookup({ disabled: true });
            $("#PG_DireccionDef").dxTextBox({ disabled: true });
            Bloquear_PG_CodPostalDIANDef();
            $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: true });
            //}

            //else if (sessionStorage.getItem("AplicacionCodigo") == 26) {
            //Bloquear los campos de la pestaña Defecto
            Bloquear_PG_TipoTercero();
            Bloquear_PG_Vendedor();
            Bloquear_PG_Ciudad();
            Bloquear_PG_Sector();
            Bloquear_PG_Barrio();
            Bloquear_PG_Entidad();
            Bloquear_PG_Sucursal();
            Bloquear_PG_TipoIdDefecto();
            $("#PG_TelefonoDef").dxTextBox({ disabled: true });
            Bloquear_PG_CCosto();
            Bloquear_PG_SubCCosto();
            Bloquear_PG_Linea();
            Bloquear_PG_Grupo();
            Bloquear_PG_Unidad();
            //Bloquear_PG_Tarifa();
            $("#txtPG_TarifaIva").dxLookup({ disabled: true });
            $("#PG_DireccionDef").dxTextBox({ disabled: true });
            Bloquear_PG_CodPostalDIANDef();
            $("#txtPG_EmailFE").dxTextBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerDireccionDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerCodPostalDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerMailDef").dxCheckBox({ disabled: true });
            $("#TxtParametrosGenerales_IntTerTelefonoDef").dxCheckBox({ disabled: true });
            //}

            //Grid pestaña Correos
            $("#ParametrosGeneralesCorreos").dxDataGrid({ disabled: true, });

            //Grid pestaña Plantillas
            $("#gridParametrosGeneralesPlantillas").dxDataGrid({ disabled: true, });

            //Grid pestaña Pos (Pendientes)
            $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid({ disabled: true, });

            $("#BtnGuardar").dxButton({ visible: false });
            $("#BtnEditar").dxButton({ visible: (datos != null) ? datos.Editar : false });


        }

        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        function GuardarParametros() {

            if (Datos_StrNombreLote == "" || Datos_StrNombreLote == null) {
                Datos_StrNombreLote = "Lote";
                $("#TxtParametrosGenerales_StrNombreLote").dxTextBox({ value: Datos_StrNombreLote });
            }

            if (Datos_StrInvDesTalla == "" || Datos_StrInvDesTalla == null) {
                Datos_StrInvDesTalla = "Talla";
                $("#TxtParametrosGenerales_StrInvDesTalla").dxTextBox({ value: Datos_StrInvDesTalla });

            }

            if (Datos_StrInvDesColor == "" || Datos_StrInvDesColor == null) {
                Datos_StrInvDesColor = "Color";
                $("#TxtParametrosGenerales_StrInvDesColor").dxTextBox({ value: Datos_StrInvDesColor });

            }

            //if (Datos_IntSaldos == 1) {
            //    Datos_IntCostoBodega = 1
            //    $("#TxtParametrosGenerales_CostoBodega").dxCheckBox({ value: 1 });
            //}


            //if (sessionStorage.getItem("AplicacionCodigo") == 23) {
            //if (Datos_IntRedondear == undefined) {

            //        Redondear();
            //    }

            //ActualizarFormato();
            //}

            var Datos = ({
                //General
                IntModoGral: Datos_IntModoGral,
                StrFormatoIValor: Datos_StrFormatoIValor,
                StrFormatoICantidad: Datos_StrFormatoICantidad,
                StrFormatoIPrecio: Datos_StrFormatoIPrecio,
                LogoEnInformes: Datos_LogoEnInformes,
                IntPlantillaDefault: Datos_IntPlantillaDefault,
                IntMargenSup: Datos_IntMargenSup,
                IntMargenInf: Datos_IntMargenInf,
                IntMargenIzq: Datos_IntMargenIzq,
                IntMargenDer: Datos_IntMargenDer,
                BitAgrupaSeccion: Datos_BitAgrupaSeccion,
                IntConcatenaNombreTercero: Datos_IntConcatenaNombreTercero,
                IntSeguridadEnCampos: Datos_IntSeguridadEnCampos,
                BitConsultaInactivos: Datos_BitConsultaInactivos,
                IntPermiteDatoCero: Datos_IntPermiteDatoCero,
                IntPermiteDatoCeroTbl: Datos_IntPermiteDatoCeroTbl,
                BitMaximizaConsulta: Datos_BitMaximizaConsulta,
                IntProcesosAdm: Datos_IntProcesosAdm,
                IntImagenes: Datos_IntImagenes,
                bitEliminaAuditoria: Datos_bitEliminaAuditoria,
                IntMesesEliminacionAu: Datos_intMesesEliminacionAu,
                IntTiempoTareas: Datos_IntTiempoTareas,
                IntDiasCopia: Datos_IntDiasCopia,
                IntGridAltoTit: Datos_IntGridAltoTit,
                IntGridAltoFila: Datos_IntGridAltoFila,
                IntGridAltoAnchar: Datos_IntGridAltoAnchar,
                //PhFacturaxInmueble: Datos_PhFacturaxInmueble,
                //IntPhTerceroAux: Datos_IntPhTerceroAux,
                //IntPhTiempoAsamblea: Datos_IntPhTiempoAsamblea,
                //IntSepararIntereses: Datos_IntSepararIntereses,
                //IntFacturaxIva: Datos_IntFacturaxIva,
                //IntIncentivoModo: Datos_IntIncentivoModo,
                //IntIncentivoPorDia: Datos_IntIncentivoPorDia,
                //IntIncentivoPorFestivo: Datos_IntIncentivoPorFestivo,
                //IntOperacionIncentivo: Datos_IntOperacionIncentivo,
                //TblIncentivoProducto: Datos_TblIncentivoProducto,
                //IntDecimalesVotos: Datos_IntDecimalesVotos,
                //IntPh: Datos_IntPh,
                //IntDecimalesEnsamble: Datos_IntDecimalesEnsamble,
                //IntInformacionXempresa: Datos_IntInformacionXempresa,

                //Parametros
                //Columna Terceros
                StrTerceroDato0: Datos_StrTerceroDato0,
                StrTerceroDato1: Datos_StrTerceroDato1,
                StrTerceroDato2: Datos_StrTerceroDato2,
                StrTerceroDato3: Datos_StrTerceroDato3,
                StrTerceroDato4: Datos_StrTerceroDato4,
                StrTerceroDato5: Datos_StrTerceroDato5,
                StrTerceroDato6: Datos_StrTerceroDato6,
                StrTerceroDato7: Datos_StrTerceroDato7,
                StrTerceroDatoN1: Datos_StrTerceroDatoN1,
                StrTerceroDatoN2: Datos_StrTerceroDatoN2,
                IntTerceroAnchoDato0: Datos_IntTerceroAnchoDato0,
                IntTerceroAnchoDato1: Datos_IntTerceroAnchoDato1,
                IntTerceroAnchoDato2: Datos_IntTerceroAnchoDato2,
                IntTerceroAnchoDato3: Datos_IntTerceroAnchoDato3,
                IntTerceroAnchoDato4: Datos_IntTerceroAnchoDato4,
                IntTerceroAnchoDato5: Datos_IntTerceroAnchoDato5,
                IntTerceroAnchoDato6: Datos_IntTerceroAnchoDato6,
                IntTerceroAnchoDato7: Datos_IntTerceroAnchoDato7,
                IntTerceroAnchoDatoN1: Datos_IntTerceroAnchoDatoN1,
                IntTerceroAnchoDatoN2: Datos_IntTerceroAnchoDatoN2,
                StrNombreContactoTecnico1: Datos_StrNombreContactoTecnico1,
                StrNombreContactoTecnico2: Datos_StrNombreContactoTecnico2,
                StrNombreContactoTecnico3: Datos_StrNombreContactoTecnico3,
                StrNombreContactoTecnico4: Datos_StrNombreContactoTecnico4,
                StrNombreContactoTecnico5: Datos_StrNombreContactoTecnico5,
                StrTerceroParametro1: Datos_StrTerceroParametro1,
                StrTerceroParametro2: Datos_StrTerceroParametro2,
                StrTerceroParametro3: Datos_StrTerceroParametro3,
                StrTerceroParametro4: Datos_StrTerceroParametro4,
                StrTerceroParametro5: Datos_StrTerceroParametro5,
                BitTerceroConsultaDato1: Datos_BitTerceroConsultaDato1,
                IntMaestrosMemoria: Datos_IntMaestrosMemoria,
                //Columna Productos
                StrParam1Producto: Datos_StrParam1Producto,
                StrParam2Producto: Datos_StrParam2Producto,
                StrParam3Producto: Datos_StrParam3Producto,
                StrParam4Producto: Datos_StrParam4Producto,
                StrParam5Producto: Datos_StrParam5Producto,
                StrParam6Producto: Datos_StrParam6Producto,
                StrParam7Producto: Datos_StrParam7Producto,
                StrParam8Producto: Datos_StrParam8Producto,
                StrParam9Producto: Datos_StrParam9Producto,
                IntParam1ProductoAncho: Datos_IntParam1ProductoAncho,
                IntParam2ProductoAncho: Datos_IntParam2ProductoAncho,
                IntParam3ProductoAncho: Datos_IntParam3ProductoAncho,
                IntParam4ProductoAncho: Datos_IntParam4ProductoAncho,
                IntParam5ProductoAncho: Datos_IntParam5ProductoAncho,
                IntParam6ProductoAncho: Datos_IntParam6ProductoAncho,
                IntParam7ProductoAncho: Datos_IntParam7ProductoAncho,
                IntParam8ProductoAncho: Datos_IntParam8ProductoAncho,
                IntParam9ProductoAncho: Datos_IntParam9ProductoAncho,
                StrProductoParametro1: Datos_StrProductoParametro1,
                StrProductoParametro2: Datos_StrProductoParametro2,
                StrProductoParametro3: Datos_StrProductoParametro3,
                StrProductoParametro4: Datos_StrProductoParametro4,
                StrProductoParametro5: Datos_StrProductoParametro5,
                StrProductoParametro6: Datos_StrProductoParametro6,
                BitProductoConsultaCodAlt: Datos_BitProductoConsultaCodAlt,
                IntLabel1Doc: Datos_IntLabel1Doc,
                IntLabel2Doc: Datos_IntLabel2Doc,
                IntLabel3Doc: Datos_IntLabel3Doc,
                StrDocParametro1: Datos_StrDocParametro1,
                IntF4ListasDePrecio: Datos_IntF4ListasDePrecio,
                StrF4Dato1: Datos_StrF4Dato1,
                StrF4Dato2: Datos_StrF4Dato2,
                IntF4TodasListas: Datos_IntF4TodasListas,
                StrF8Dato1: Datos_StrF8Dato1,
                StrF8Dato2: Datos_StrF8Dato2,
                IntF8SoloBodega: Datos_IntF8SoloBodega,
                IntF6TodasListas: Datos_IntF6TodasListas,
                IntF6ProdutosSinSaldo: Datos_IntF6ProdutosSinSaldo,

                //Administrativo
                StrFormatoValor: Datos_StrFormatoValor,
                StrFormatoValorD: Datos_StrFormatoValorD,
                StrFormatoPrecio: Datos_StrFormatoPrecio,
                StrFormatoCantidad: Datos_StrFormatoCantidad,
                StrFormatoPorcentaje: Datos_StrFormatoPorcentaje,
                IntDecimalesAdm: Datos_IntDecimalesAdm,
                IntDecimalesAdmD: Datos_IntDecimalesAdmD,
                IntDecimalesPrecio: Datos_IntDecimalesPrecio,
                IntDecimalesCan: Datos_IntDecimalesCan,
                IntDecimalesPorcentaje: Datos_IntDecimalesPorcentaje,
                IntCasoValidaContrato: Datos_IntCasoValidaContrato,
                IntControlDiasCartera: Datos_IntControlDiasCartera,
                IntDiasBloqueoCartera: Datos_IntDiasBloqueoCartera,
                IntCalculaCartera: Datos_IntCalculaCartera,
                IntFormaCarteraCXP: Datos_IntFormaCarteraCXP,
                StrCrmParametro1: Datos_StrCrmParametro1,
                StrCrmParametro2: Datos_StrCrmParametro2,
                IntMostrarTransDoc: Datos_IntMostrarTransDoc,
                IntMostrarFecVen: Datos_IntMostrarFecVen,
                IntModFechas: Datos_IntModFechas,
                IntFecha1: Datos_IntFecha1,
                IntFecha2: Datos_IntFecha2,
                IntFecha3: Datos_IntFecha3,
                IntFecha4: Datos_IntFecha4,
                StrDesFecha1: Datos_StrDesFecha1,
                StrDesFecha2: Datos_StrDesFecha2,
                StrDesFecha3: Datos_StrDesFecha3,
                StrDesFecha4: Datos_StrDesFecha4,
                StrCrmParametro3: Datos_StrCrmParametro3,
                StrCrmParametro4: Datos_StrCrmParametro4,
                IntColorEstado: Datos_IntColorEstado,

                //Happgi Plus
                KardexDef: Datos_KardexPorDefecto,
                IntProcesaPEntradas: Datos_IntPrimeroEntradas,
                IntSaldoCero: Datos_IntSaldos,
                IntValidaCosteoSalidas: Datos_IntValidaCosteoSalidas,
                IntCostoSaldoNegativo: Datos_IntCostoSaldoNegativo,
                IntInvUbicacion: Datos_IntInvUbicacion,
                IntValuacionInventario: Datos_IntValuacionInventario,
                IntKardexAut: Datos_IntKardexAut,
                IntIncluyeDescuentoEnCosto: Datos_IntIncluyeDescuento,
                IntFormaCosteo: Datos_IntPorDivision,
                IntPorUtilidadSobreVenta: Datos_IntUtilidadVenta,
                IntActualizaPrecio1: Datos_IntActualizaPrecio1,
                IntActualizaPrecioAuto: Datos_IntActualizacionAutomatica,
                IntReordenar: Datos_IntRedondear,

                //Nuevos campos edicion >1
                IntInventarioLote: Datos_IntInvLote,
                StrNombreLote: Datos_StrNombreLote,
                IntInvTalla: Datos_IntInvTalla,
                StrInvDesTalla: Datos_StrInvDesTalla,
                IntInvColor: Datos_IntInvColor,
                StrInvDesColor: Datos_StrInvDesColor,
                IntDescLista: Datos_IntDescLista,
                StrDescSerie: Datos_StrDescSerie,
                StrDescSerie1: Datos_StrDescSerie1,
                StrDescSerie2: Datos_StrDescSerie2,
                StrDescSerie3: Datos_StrDescSerie3,
                StrIvaGeneral: Datos_StrIvaGeneral,
                IntFechaLote: Datos_IntFechaLote,
                IntUbicacionLote: Datos_IntUbicacionLote,
                IntUltUbicacionLote: Datos_IntUltUbicacionLote,
                IntUsuarioLote: Datos_IntUsuarioLote,
                IntPesoLote: Datos_IntPesoLote,
                IntCostoLote: Datos_IntCostoLote,
                IntFactorLote: Datos_IntFactorLote,
                IntFormatoTerceroPuntos: Datos_IntFormatoTerceroPuntos,
                IntCostoBodega: Datos_IntCostoBodega,

                //Campos Defecto
                TblTiposTerceroDef: txt_hgi_PG_TipoTercero,
                TblVendedoresDef: txt_hgi_PG_Vendedor,
                TblCiudadesDef: txt_hgi_PG_Ciudad,
                TblSectoresDef: txt_hgi_PG_Sector,
                TblBarriosDef: txt_hgi_PG_Barrio,
                TblEntidadesDef: txt_hgi_PG_Entidad,
                TblSucursalesDef: txt_hgi_PG_Sucursal,
                StrTerTipoIdDef: txt_hgi_PG_TipoIdDefecto,
                StrTerTelefonoDef: Datos_PG_TelefonoDef,
                TblCCostoDef: txt_hgi_PG_CCosto,
                TblSubCCostoDef: txt_hgi_PG_SubCCosto,
                TblLineasDef: txt_hgi_PG_Linea,
                TblGruposDef: txt_hgi_PG_Grupo,
                TblUnidadesDef: txt_hgi_PG_Unidad,
                TblFormasDePAgoDef: Datos_TblFormasDePAgoDef,
                TblActividadDef: Datos_TblActividadDef,
                TblCausasDef: Datos_TblCausasDef,
                TblDiagnosticosDef: Datos_TblDiagnosticosDef,
                TblTiposEventoDef: Datos_TblTiposEventoDef,
                TblNivelEventoDef: Datos_TblNivelEventoDef,
                TblEstadosDef: Datos_TblEstadosDef,
                TblReferenciasDef: Datos_TblReferenciasDef,
                TblEstadosCierre: Datos_TblEstadosCierre,
                //TblIvasDef: txt_hgi_PG_Tarifa,
                TblIvasDef: Datos_TblIvasDef,
                StrTerDireccionDef: Datos_PG_DireccionDef,
                StrTerCodPostalDef: txt_hgi_PG_CodPostalDIANDef,
                StrTerMailDef: Datos_PG_EmailFEDef,
                IntTerDireccionDef: Datos_PGIntTerDireccionDef,
                IntTerMailDef: Datos_PGIntTerMailDef,
                IntTerTelefonoDef: Datos_PGIntTerTelefonoDef,
                IntTerCodPostalDef: Datos_PGIntTerCodPostalDef,
                TblTercerosDef: Datos_TblTercerosDef,
                IntTipoPersonaDef: Datos_IntTipoPersonaDef,
                IntRegimenDef: Datos_IntRegimenDef,

                //Contable
                IntInterfazLinea: Datos_IntInterfazLinea,
                IntConCuadra: Datos_IntConCuadra,
                IntDescuadreInterfaz: Datos_IntDescuadreInterfaz,
                IntDecimalesCon: Datos_IntDecimalesCon,
                StrFormatoValorContable: Datos_StrFormatoValorContable,
                //IntFormatoDocumentoCon: txt_hgi_ContableIntFormatoDocumentoCon,
                IntFormatoDocumentoCon: Datos_IntFormatoDocumentoCon,

                //Nómina/Generales
                IntInTervalo: Datos_IntInTerValo,
                IntPeriodosNom: Datos_IntPeriodosNom,
                StrFormatoCantidadN: Datos_StrFormatoCantidadN,
                StrFormatoValorN: Datos_StrFormatoValorN,
                IntDecimalesNom: Datos_IntDecimalesNom,
                IntFormatoDocumentoNom: txt_hgi_NominaIntFormatoDocumentoNom,

                //Nómina/Conceptos
                StrConceptoBasico: txt_hgi_NominaStrConceptoBasico,
                StrConceptoBasicoTurno: txt_hgi_NominaStrConceptoBasicoTurno,
                StrCHorasOD: txt_hgi_NominaStrCHorasOD,
                StrCHorasON: txt_hgi_NominaStrCHorasON,
                StrCHorasFD: txt_hgi_NominaStrCHorasFD,
                StrCHorasFN: txt_hgi_NominaStrCHorasFN,
                StrCHorasED: txt_hgi_NominaStrCHorasED,
                StrCHorasEN: txt_hgi_NominaStrCHorasEN,
                StrCHorasEFD: txt_hgi_NominaStrCHorasEFD,
                StrCHorasEFN: txt_hgi_NominaStrCHorasEFN,
                StrConceptoCesantias: txt_hgi_NominaStrConceptoCesantias,
                StrConceptoIntCesantias: txt_hgi_NominaStrConceptoIntCesantias,
                StrConceptoPrima: txt_hgi_NominaStrConceptoPrima,
                StrConceptoVacaciones: txt_hgi_NominaStrConceptoVacaciones,
                StrConceptoVacacionesCom: txt_hgi_NominaStrConceptoVacacionesCom,
                StrConceptoApoyoSostenimiento: Datos_StrConceptoApoyoSostenimiento,

                //Pos
                IntMostrarBanco: Datos_IntMostrarBanco,
                IntModificaFPago: Datos_IntModificaFPago,
                IntCreaMaestroPV: Datos_IntCreaMaestroPV,
                IntTempxUsuario: Datos_IntTempxUsuario,
                BitAutoGuardarPos: Datos_BitAutoGuardarPos,
                StrPOSParametro1: Datos_StrPOSParametro1,
                StrPOSParametro2: Datos_StrPOSParametro2,
                IntFormatoRetiroPos: Datos_IntFormatoRetiroPos,
                IntPBalanza: Datos_IntPBalanza,
                IntPBalanzaBs: Datos_IntPBalanzaBs,
                IntPBalanzaBDatos: Datos_IntPBalanzaBDatos,
                IntPBalanzaParidad: Datos_IntPBalanzaParidad,
                IntPBalanzaBParada: Datos_IntPBalanzaBParada
            });

            SrvParametrosGenerales.Editar(Datos).then(function (data) {
                ActualizarFormato();
                //CargarCampos(Datos);

                InhabilitarCampos(data);

                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');



                if (modo_contable != Datos_IntModoGral) {
                    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                    var modo;
                    modo_contable = Datos_IntModoGral;

                    if (Datos_IntModoGral == 0) {
                        $("#lbl_titulo_modoc").text("Modo: PCGA");
                        modo = 0;
                    } else if (Datos_IntModoGral == 1) {
                        $("#lbl_titulo_modoc").text("Modo: NIIF");
                        modo = 1
                    } else {
                        $("#lbl_titulo_modoc").text("Modo: " + datos_usuario[0].IntModoCo == 0 ? "Modo: PCGA" : "Modo: NIIF");
                        modo = datos_usuario[0].IntModoCo
                    }

                    SrvUsuarios.CambioEmpresa(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd, modo, datos_usuario[0].StrMoneda, datos_usuario[0].Aplicacion).then(function (data) {
                        try {
                            if (data != null) {

                                if (data.JwtToken != null && data.JwtToken != "") {
                                    imagen_de_carga = false;
                                    SessionStorageToken(data);
                                    $rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', true);

                                    //Actualiza el periodo en el MasterPage
                                    SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
                                        Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, modo);
                                        imagen_de_carga = true;
                                    });

                                    if (data.Notificacion != null) {
                                        index_validaciones_inventario = 0;
                                        var datos = JSON.parse(data.Notificacion.Mensaje);
                                        lista_validaciones_inventario = datos;
                                        LoadSwalMensajeValidaciones(lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"]);
                                    }

                                } else {
                                    LoadSwalBasic('warning', 'Notificación', 'Autenticación inválida.', 'btn btn-warning', 'Aceptar');
                                }


                            }
                        } catch (e) {
                            $('#wait').hide();
                            LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
                        }
                    });

                }


                try {
                    //Se actualizan los parametros generales configurados en la session del usuario.
                    $rootScope.ActualizarParametrosGeneralesConfig();

                } catch (e) {

                }

            }), function (response) {
                $('#txtIntIdTransaccion').focus();
            };
        }

        function ActualizarFormato() {


            var datoss = ({

                //Campos de la pestaña Formato/Administrativo 
                StrCampo1: Datos_StrCampo1,
                StrCampo2: Datos_StrCampo2,

            });

            SrvParametrosGenerales.EditarFormato(datoss).then(function (data) {
                //CargarCampos(datoss);
                //GuardarParametros();

                //GuardarParametros();

                InhabilitarCampos(data);

                //    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');


                //    try {
                //        //Se actualizan los parametros generales configurados en la session del usuario.

                //        $rootScope.ActualizarParametrosGeneralesConfig();

                //    } catch (e) {

                //    }

                //}, function (response) {
                //    $('#txtIntIdTransaccion').focus();
            });
        }

        function CambiarTab(Tab) {
            $("#tabs_parametros_General").removeClass("active");
            $("#tabs_parametros_content_General").removeClass("active");

            $("#tabs_parametros_Params").removeClass("active");
            $("#tabs_parametros_content_Params").removeClass("active");

            $("#tabs_parametros_Admin").removeClass("active");
            $("#tabs_parametros_content_Admin").removeClass("active");

            $("#tabs_parametros_Contable").removeClass("active");
            $("#tabs_parametros_content_Contable").removeClass("active");

            $("#tabs_parametros_Nomina").removeClass("active");
            $("#tabs_parametros_content_Nomina").removeClass("active");

            $("#tabs_parametros_Pos").removeClass("active");
            $("#tabs_parametros_content_Pos").removeClass("active");

            $("#tabs_parametros_CRM").removeClass("active");
            $("#tabs_parametros_content_CRM").removeClass("active");

            $("#tabs_parametros_Mensajes").removeClass("active");
            $("#tabs_parametros_content_Mensajes").removeClass("active");

            $("#tabs_parametros_Plantilla").removeClass("active");
            $("#tabs_parametros_content_Plantilla").removeClass("active");

            $("#tabs_parametros_Defecto").removeClass("active");
            $("#tabs_parametros_content_Defecto").removeClass("active");

            $("#tabs_parametros_" + Tab).addClass("active");
            $("#tabs_parametros_content_" + Tab).addClass("active");
            $("#tabs_parametros_" + Tab).click();

        }

        function CambiarTabAdmin(Tab) {

            if ($rootScope.Edicion > 1) {

                $("#tabs_parametrosAdmin_General").removeClass("active");
                $("#tabs_parametrosAdmin_content_General").removeClass("active");

                $("#tabs_parametrosAdmin_Inventarios").removeClass("active");
                $("#tabs_parametrosAdmin_content_Inventarios").removeClass("active");

                $("#tabs_parametrosAdmin_Cartera").removeClass("active");
                $("#tabs_parametrosAdmin_content_Cartera").removeClass("active");

                $("#tabs_parametrosAdmin_Documentos").removeClass("active");
                $("#tabs_parametrosAdmin_content_Documentos").removeClass("active");

                $("#tabs_parametrosAdmin_Formato").removeClass("active");
                $("#tabs_parametrosAdmin_content_Formato").removeClass("active");

                $("#tabs_parametrosAdmin_Pos").removeClass("active");
                $("#tabs_parametrosAdmin_content_Pos").removeClass("active");

                $("#tabs_parametrosAdmin_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_content_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_" + Tab).click()

            }
            else if ($rootScope.Edicion == 1) {

                $("#tabs_parametrosAdmin_General").removeClass("active");
                $("#tabs_parametrosAdmin_content_General").removeClass("active");

                $("#tabs_parametrosAdmin_Inventarios").removeClass("active");
                $("#tabs_parametrosAdmin_content_Inventarios").removeClass("active");

                $("#tabs_parametrosAdmin_Documentos").removeClass("active");
                $("#tabs_parametrosAdmin_content_Documentos").removeClass("active");

                $("#tabs_parametrosAdmin_Formato").removeClass("active");
                $("#tabs_parametrosAdmin_content_Formato").removeClass("active");

                $("#tabs_parametrosAdmin_Pos").removeClass("active");
                $("#tabs_parametrosAdmin_content_Pos").removeClass("active");

                $("#tabs_parametrosAdmin_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_content_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_" + Tab).click()
            }

            else if ($rootScope.Edicion == -1) {

                $("#tabs_parametrosAdmin_General").removeClass("active");
                $("#tabs_parametrosAdmin_content_General").removeClass("active");

                $("#tabs_parametrosAdmin_Documentos").removeClass("active");
                $("#tabs_parametrosAdmin_content_Documentos").removeClass("active");

                $("#tabs_parametrosAdmin_Formato").removeClass("active");
                $("#tabs_parametrosAdmin_content_Formato").removeClass("active");

                $("#tabs_parametrosAdmin_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_content_" + Tab).addClass("active");
                $("#tabs_parametrosAdmin_" + Tab).click()
            }
        }

        function CambiarTabNomina(Tab) {

            $("#tabs_parametros_Nomina" + Tab).addClass("active");
            $("#tabs_parametros_content_Nomina" + Tab).addClass("active");
            $("#tabs_parametros_Nomina" + Tab).click();

            $("#tabs_parametrosNom_General").removeClass("active");
            $("#tabs_parametrosNom_content_General").removeClass("active");

            $("#tabs_parametrosNom_Conceptos").removeClass("active");
            $("#tabs_parametrosNom_content_Conceptos").removeClass("active");

            $("#tabs_parametrosNom_" + Tab).addClass("active");
            $("#tabs_parametrosNom_content_" + Tab).addClass("active");
            $("#tabs_parametrosNom_" + Tab).click();
        }

        function TeclaEnterParametrosGenerales(campo) {
            var intervalo_cambio = 100;

            switch (campo) {
                //Campos Pestaña General
                case "TxtPrm_General_IntModoGral":
                    setTimeout(function () { $('input[accesskey="TxtPrm_General_StrFormatoIValor"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_General_StrFormatoIValor":
                    setTimeout(function () { $('input[accesskey="TxtPrm_General_StrFormatoICantidad"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_General_StrFormatoICantidad":
                    setTimeout(function () { $('input[accesskey="TxtPrm_General_StrFormatoIPrecio"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_General_StrFormatoIPrecio":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_StrFormatoValor"]').focus(); }, intervalo_cambio);
                    break;

                //Campos Pestaña Parametros
                case "TxtParametrosGenerales_Params_StrTerceroDato0":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato0"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato0":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato3":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato3":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato4":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato4":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato5"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato5":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato5"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato5":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato6"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato6":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato6"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato6":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato7"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDato7":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDato7"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDato7":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDatoN1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDatoN1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDatoN2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroDatoN2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntTerceroAnchoDatoN2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrNombreContactoTecnico1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrNombreContactoTecnico1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrNombreContactoTecnico2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrNombreContactoTecnico2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrNombreContactoTecnico3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrNombreContactoTecnico3":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrNombreContactoTecnico4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrNombreContactoTecnico4":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrNombreContactoTecnico5"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrNombreContactoTecnico5":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroParametro1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroParametro1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroParametro2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroParametro2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroParametro3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroParametro3":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroParametro4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroParametro4":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroParametro5"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrTerceroParametro5":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_BitTerceroConsultaDato1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_BitTerceroConsultaDato1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntMaestrosMemoria"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntMaestrosMemoria":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam1Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam1Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam1ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam1ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam2Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam2Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam2ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam2ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam3Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam3Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam3ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam3ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam4Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam4Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam4ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam4ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam5Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam5Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam5ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam5ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam6Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam6Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam6ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam6ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam7Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam7Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam7ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam7ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam8Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam8Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam8ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam8ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrParam9Producto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrParam9Producto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntParam9ProductoAncho"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntParam9ProductoAncho":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro3":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro4":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro5"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro5":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrProductoParametro6"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrProductoParametro6":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_BitProductoConsultaCodAlt"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_BitProductoConsultaCodAlt":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntLabel1Doc"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntLabel1Doc":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntLabel2Doc"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntLabel2Doc":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntLabel3Doc"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntLabel3Doc":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrDocParametro1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrDocParametro1":
                    if ($rootScope.Edicion == 1) {
                        $("#TxtParametrosGenerales_Params_StrDocParametro1").dxTextBox({ tabIndex: 10532170 });
                        CambiarTab("Pos");
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Pos_Formato"]').focus(); }, intervalo_cambio);
                    }
                    if ($rootScope.Edicion > 1) {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF4ListasDePrecio"]').focus(); }, intervalo_cambio);
                    }

                    break;

                case "TxtParametrosGenerales_Params_IntF4ListasDePrecio":
                    if (Datos_IntF4ListasDePrecio == 1 && Datos_IntF4TodasListas == 0) {
                        $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ tabIndex: 10532165 });
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrF4Dato1"]').focus(); }, intervalo_cambio);
                    } else if (Datos_IntF4ListasDePrecio == 1 && Datos_IntF4TodasListas == 1) {
                        $("#TxtParametrosGenerales_Params_IntF4TodasListas").dxCheckBox({ tabIndex: 10532163 });
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF4TodasListas"]').focus(); }, intervalo_cambio);
                    } else {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrF8Dato1"]').focus(); }, intervalo_cambio);
                    };
                    break;

                case "TxtParametrosGenerales_Params_StrF4Dato1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrF4Dato2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrF4Dato2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF4TodasListas"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntF4TodasListas":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrF8Dato1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrF8Dato1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrF8Dato2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_StrF8Dato2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF8SoloBodega"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntF8SoloBodega":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF6TodasListas"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntF6TodasListas":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Params_IntF6ProdutosSinSaldo":
                    if ($rootScope.Edicion > 1) {
                        CambiarTab("Contable");
                        setTimeout(function () { $('#TxtPrm_Contable_IntInterfazLinea').focus(); }, intervalo_cambio);
                    } else if ($rootScope.Edicion == 1 && sessionStorage.getItem("AplicacionCodigo") == 26) {
                        CambiarTab("Pos");
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Pos_Formato"]').focus(); }, intervalo_cambio);
                    }
                    break;

                //Campos Pestaña Administrativo/General
                case "TxtPrm_AdminGeneral_StrFormatoValor":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_StrFormatoValorD"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_StrFormatoValorD":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_StrFormatoPrecio"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_StrFormatoPrecio":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_StrFormatoCantidad"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_StrFormatoCantidad":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_StrFormatoPorcentaje"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_StrFormatoPorcentaje":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_IntDecimalesAdm"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_IntDecimalesAdm":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_IntDecimalesAdmD"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_IntDecimalesAdmD":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_IntDecimalesPrecio"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_IntDecimalesPrecio":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_IntDecimalesCan"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_IntDecimalesCan":
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminGeneral_IntDecimalesPorcentaje"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminGeneral_IntDecimalesPorcentaje":
                    if ($rootScope.Edicion >= 1) {
                        $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ tabIndex: 10532800 });
                        $("#TxtPrm_AdminPos_Banco").dxCheckBox({ tabIndex: 10532801 });
                        setTimeout(function () { $('input[accesskey="TxtPrm_AdminPos_Banco"]').focus(); }, intervalo_cambio);
                        break;
                    } else {
                        $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ tabIndex: 10532236 });
                        setTimeout(function () { $('#TxtParametrosGenerales_Pos_IntCreaMaestroPV').focus(); }, intervalo_cambio);
                        break;
                    }

                case "TxtParametrosGenerales_StrIvaGeneral":
                    //CambiarTabAdmin("Formato", $rootScope.Edicion);
                    //setTimeout(function () { $('input[accesskey="TxtPrm_AdminFormato_StrCampo1"]').focus(); }, intervalo_cambio);
                    if ($rootScope.Edicion > 1) {
                        CambiarTab("Params");
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato0"]').focus(); }, intervalo_cambio);
                        break;
                    } else {
                        if (sessionStorage.getItem("AplicacionCodigo") == 23) {
                            CambiarTab("Defecto");
                            envia_foco_al_siguiente_campo(105328001)
                        }
                        if (sessionStorage.getItem("AplicacionCodigo") == 24) {
                            CambiarTab("Contable");
                            setTimeout(function () { $('#TxtPrm_Contable_IntInterfazLinea').focus(); }, intervalo_cambio);
                        }
                        if (sessionStorage.getItem("AplicacionCodigo") == 25) {
                            CambiarTab("Nomina");
                            CambiarTabNomina("General");
                            setTimeout(function () { $('#TxtPrm_Nomina_IntInTerValo').focus(); }, intervalo_cambio);
                        }
                        if (sessionStorage.getItem("AplicacionCodigo") == 26) {
                            if ($rootScope.Edicion == 1) {
                                CambiarTab("Params");
                                setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrDocParametro1"]').focus(); }, intervalo_cambio);
                            }
                            if ($rootScope.Edicion > 1) {
                                CambiarTab("Params");
                                setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato0"]').focus(); }, intervalo_cambio);
                            }
                        }
                        break;
                    }
                    break;

                //Campos del tab Administrativo para Happgi plus edición 1
                case "TxtParametrosGenerales_KardexPorDefecto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_PrimeroEntradas"]').focus(); }, intervalo_cambio);
                    break;


                case "TxtParametrosGenerales_PrimeroEntradas":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Saldos"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Saldos":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_ValidaCosteoSalidas"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_ValidaCosteoSalidas":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Valuacion"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Valuacion":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Costeo"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Costeo":
                    if ($rootScope.Edicion > 1) {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_IntInventarioLote"]').focus(); }, intervalo_cambio);
                        break;
                    } else if ($rootScope.Edicion == 1) {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_IncluyeDescuento"]').focus(); }, intervalo_cambio);
                        break;
                    }

                case "TxtParametrosGenerales_IntInventarioLote":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_IntInvTalla"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_IntInvTalla":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_IntInvColor"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_IntInvColor":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrNombreLote"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrNombreLote":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrInvDesTalla"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrInvDesTalla":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrInvDesColor"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrInvDesColor":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_IncluyeDescuento"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_IncluyeDescuento":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_PorDivision"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_PorDivision":
                    if ($rootScope.Edicion > 1) {
                        $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({ tabIndex: 10532228 });
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_UtilidadVenta"]').focus(); }, intervalo_cambio);
                    } else {
                        $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({ tabIndex: 10532228 });
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_UtilidadVenta"]').focus(); }, intervalo_cambio);
                    }
                    break;

                case "TxtParametrosGenerales_UtilidadVenta":
                    if ($rootScope.Edicion > 1) {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_PrecioCosto"]').focus(); }, intervalo_cambio);
                        break;
                    } else if ($rootScope.Edicion == 1) {
                        $("#TxtParametrosGenerales_UtilidadVenta").dxCheckBox({ tabIndex: 10532236 });
                        CambiarTabAdmin("Documentos", $rootScope.Edicion);
                        setTimeout(function () { $('#TxtParametrosGenerales_StrIvaGeneral').focus(); }, intervalo_cambio);
                        break;
                    }
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_PrecioCosto"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_PrecioCosto":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_ActualizacionAutomatica"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_ActualizacionAutomatica":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Redondear"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Redondear":
                    if ($rootScope.Edicion > 1) {
                        CambiarTabAdmin("Cartera", $rootScope.Edicion);
                        setTimeout(function () { $('#TxtParametrosGenerales_CarteraFormaCxC').focus(); }, intervalo_cambio);
                        break;
                    }
                    else if ($rootScope.Edicion == 1) {
                        $("#TxtParametrosGenerales_Redondear").dxSelectBox({ tabIndex: 10532236 });
                        CambiarTabAdmin("Documentos", $rootScope.Edicion);
                        setTimeout(function () { $('#TxtParametrosGenerales_StrIvaGeneral').focus(); }, intervalo_cambio);
                        break;
                    }

                case "TxtParametrosGenerales_CarteraFormaCxC":
                    if ($rootScope.Edicion > 1) {
                        setTimeout(function () { $('#TxtParametrosGenerales_CarteraFormaCxP').focus(); }, intervalo_cambio);
                    }
                    break;

                case "TxtParametrosGenerales_CarteraFormaCxP":
                    if ($rootScope.Edicion > 1) {
                        CambiarTabAdmin("Documentos", $rootScope.Edicion);
                        $("#TxtParametrosGenerales_IntDescLista").dxCheckBox({ tabIndex: 10532232 });
                        envia_foco_al_siguiente_campo(10532231)
                    }
                    break;

                case "TxtParametrosGenerales_IntDescLista":
                    if ($rootScope.Edicion > 1) {
                        $("#TxtParametrosGenerales_IntDescLista").dxCheckBox({ tabIndex: 10532232 });
                        //$("#TxtParametrosGenerales_StrIvaGeneral").dxLookup({ tabIndex: 10532230 });
                        envia_foco_al_siguiente_campo(10532232)
                    }
                    break;

                case "TxtParametrosGenerales_IntDescLista":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrDescSerie"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrDescSerie":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrDescSerie1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrDescSerie1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrDescSerie2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrDescSerie2":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_StrDescSerie3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_StrDescSerie3":
                    setTimeout(function () { $('TxtParametrosGenerales_StrIvaGeneral').focus(); }, intervalo_cambio);
                    break;

                //Campos pestaña Formato/admin
                //case "TxtPrm_AdminFormato_StrCampo1":
                //    setTimeout(function () { $('input[accesskey="TxtPrm_AdminFormato_StrCampo2"]').focus(); }, intervalo_cambio);
                //    break;

                //case "TxtPrm_AdminFormato_StrCampo2":
                //    if ($rootScope.Edicion > 1) {
                //        CambiarTab("Params");
                //        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato0"]').focus(); }, intervalo_cambio);
                //        break;
                //    } else {
                //        if (sessionStorage.getItem("AplicacionCodigo") == 23) {
                //            $("#TxtPrm_AdminFormato_StrCampo2").dxTextBox({ tabIndex: 10532801 });
                //            CambiarTab("Defecto");
                //            setTimeout(function () { $('#txt_filtro_PG_TipoTercero').focus(); }, intervalo_cambio);
                //        }
                //        if (sessionStorage.getItem("AplicacionCodigo") == 24) {
                //            CambiarTab("Contable");
                //            setTimeout(function () { $('#TxtPrm_Contable_IntInterfazLinea').focus(); }, intervalo_cambio);
                //        }
                //        if (sessionStorage.getItem("AplicacionCodigo") == 25) {
                //            CambiarTab("Nomina");
                //            CambiarTabNomina("General");
                //            setTimeout(function () { $('#TxtPrm_Nomina_IntInTerValo').focus(); }, intervalo_cambio);
                //        }
                //        if (sessionStorage.getItem("AplicacionCodigo") == 26) {
                //            if ($rootScope.Edicion == 1) {
                //                CambiarTab("Params");
                //                setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrDocParametro1"]').focus(); }, intervalo_cambio);
                //            }
                //            if ($rootScope.Edicion > 1) {
                //                CambiarTab("Params");
                //                setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Params_StrTerceroDato0"]').focus(); }, intervalo_cambio);
                //            }
                //        }
                //        break;
                //    }

                case "TxtPrm_AdminCRM_Parametro1":
                    $("#TxtPrm_AdminCRM_Parametro1").dxTextBox({ tabIndex: 10532802 });
                    $("#TxtPrm_AdminCRM_Parametro2").dxTextBox({ tabIndex: 10532803 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_Parametro2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_Parametro2":
                    $("#TxtPrm_AdminCRM_Parametro2").dxTextBox({ tabIndex: 10532803 });
                    $("#TxtPrm_AdminCRM_Parametro3").dxTextBox({ tabIndex: 10532804 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_Parametro3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_Parametro3":
                    $("#TxtPrm_AdminCRM_Parametro3").dxTextBox({ tabIndex: 10532804 });
                    $("#TxtPrm_AdminCrm_MostrarTransDoc").dxCheckBox({ tabIndex: 10532805 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_MostrarTransDoc"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_MostrarTransDoc":
                    $("#TxtPrm_AdminCrm_MostrarTransDoc").dxCheckBox({ tabIndex: 10532805 });
                    $("#TxtPrm_AdminCrm_MostrarFecVen").dxCheckBox({ tabIndex: 10532806 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_MostrarFecVen"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_MostrarFecVen":
                    $("#TxtPrm_AdminCrm_MostrarFecVen").dxCheckBox({ tabIndex: 10532806 });
                    $("#TxtPrm_AdminCrm_ModFechas").dxCheckBox({ tabIndex: 10532807 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_ModFechas"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_ModFechas":
                    $("#TxtPrm_AdminCrm_ModFechas").dxCheckBox({ tabIndex: 10532807 });
                    $("#TxtPrm_AdminCrm_Fecha1").dxCheckBox({ tabIndex: 10532808 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_Fecha1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_Fecha1":
                    $("#TxtPrm_AdminCrm_Fecha1").dxCheckBox({ tabIndex: 10532808 });
                    $("#TxtPrm_AdminCRM_DesFecha1").dxTextBox({ tabIndex: 10532809 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_DesFecha1"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_DesFecha1":
                    $("#TxtPrm_AdminCRM_DesFecha1").dxTextBox({ tabIndex: 10532809 });
                    $("#TxtPrm_AdminCrm_Fecha2").dxCheckBox({ tabIndex: 10532810 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_Fecha2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_Fecha2":
                    $("#TxtPrm_AdminCrm_Fecha2").dxCheckBox({ tabIndex: 10532810 });
                    $("#TxtPrm_AdminCRM_DesFecha2").dxTextBox({ tabIndex: 10532811 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_DesFecha2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_DesFecha2":
                    $("#TxtPrm_AdminCRM_DesFecha2").dxTextBox({ tabIndex: 10532811 });
                    $("#TxtPrm_AdminCrm_Fecha3").dxCheckBox({ tabIndex: 10532812 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_Fecha3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_Fecha3":
                    $("#TxtPrm_AdminCrm_Fecha3").dxCheckBox({ tabIndex: 10532812 });
                    $("#TxtPrm_AdminCRM_DesFecha3").dxTextBox({ tabIndex: 10532813 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_DesFecha3"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_DesFecha3":
                    $("#TxtPrm_AdminCRM_DesFecha3").dxTextBox({ tabIndex: 10532813 });
                    $("#TxtPrm_AdminCrm_Fecha4").dxCheckBox({ tabIndex: 10532814 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_Fecha4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_Fecha4":
                    $("#TxtPrm_AdminCrm_Fecha4").dxCheckBox({ tabIndex: 10532814 });
                    $("#TxtPrm_AdminCRM_DesFecha4").dxTextBox({ tabIndex: 10532815 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_DesFecha4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_DesFecha4":
                    $("#TxtPrm_AdminCRM_DesFecha4").dxTextBox({ tabIndex: 10532815 });
                    $("#TxtPrm_AdminCRM_Parametro4").dxTextBox({ tabIndex: 10532816 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCRM_Parametro4"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCRM_Parametro4":
                    $("#TxtPrm_AdminCRM_Parametro4").dxTextBox({ tabIndex: 10532816 });
                    $("#TxtPrm_AdminCrm_ColorEstado").dxSelectBox({ tabIndex: 10532817 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_AdminCrm_ColorEstado"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_AdminCrm_ColorEstado":
                    if ($rootScope.Edicion > 1) {
                        $("#txtCRM_TblActividadDef").dxLookup({ tabIndex: 10532818 });
                        setTimeout(function () { $('#txtCRM_TblActividadDef').focus(); }, intervalo_cambio);
                        break;
                    }

                //Campos pestaña POS/admin
                case "TxtPrm_AdminPos_Banco":
                    if ($rootScope.Edicion > 1) {
                        $("#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos").dxLookup({ tabIndex: 10532802 });
                        setTimeout(function () { $('#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos').focus(); }, intervalo_cambio);
                    } else {
                        $("#TxtPrm_AdminGeneral_IntFormatoTerceroPuntos").dxLookup({ tabIndex: -1 });
                        $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ tabIndex: 10532210 });
                        setTimeout(function () { $('#TxtParametrosGenerales_Pos_IntCreaMaestroPV').focus(); }, intervalo_cambio);
                    }
                    break;

                case "TxtPrm_AdminGeneral_IntFormatoTerceroPuntos":
                    $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ tabIndex: 10532803 });
                    setTimeout(function () { $('#TxtParametrosGenerales_Pos_IntCreaMaestroPV').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Pos_IntCreaMaestroPV":
                    if ($rootScope.Edicion >= 1) {
                        $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ tabIndex: 10532210 });
                        CambiarTabAdmin("Inventarios", $rootScope.Edicion);
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_KardexPorDefecto"]').focus(); }, intervalo_cambio);
                        break;
                    } else {
                        $("#TxtParametrosGenerales_Pos_IntCreaMaestroPV").dxCheckBox({ tabIndex: 10532236 });
                        CambiarTabAdmin("Documentos", $rootScope.Edicion);
                        setTimeout(function () { $('#TxtParametrosGenerales_StrIvaGeneral').focus(); }, intervalo_cambio);
                        break;
                    }



                //Campos Pestaña Contable
                case "TxtPrm_Contable_IntInterfazLinea":
                    setTimeout(function () { $('#TxtPrm_Contable_IntConCuadra').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Contable_IntConCuadra":
                    setTimeout(function () { $('#TxtPrm_Contable_IntDescuadreInterfaz').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Contable_IntDescuadreInterfaz":
                    setTimeout(function () { $('input[accesskey="TxtPrm_Contable_IntDecimalesCon"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Contable_IntDecimalesCon":
                    $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ tabIndex: 1053235 });
                    setTimeout(function () { $('input[accesskey="TxtPrm_Contable_StrFormatoValorContable"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Contable_StrFormatoValorContable":
                    $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ tabIndex: 1053235 });
                    $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ tabIndex: 1053236 });
                    setTimeout(function () { $('#TxtPrm_Contable_IntFormatoDocumentoCon').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Contable_IntFormatoDocumentoCon":
                    if ($rootScope.Edicion > 1) {
                        CambiarTab("Nomina");
                        CambiarTabNomina("General");
                        setTimeout(function () { $('#TxtPrm_Nomina_IntInTerValo').focus(); }, intervalo_cambio);
                    } else {
                        $("#TxtPrm_Contable_IntFormatoDocumentoCon").dxLookup({ tabIndex: 105328001 });
                        CambiarTab("Defecto");
                        //setTimeout(function () { $('#txt_filtro_PG_TipoTercero').focus(); }, intervalo_cambio);
                        envia_foco_al_siguiente_campo(105328001)

                    }
                    break;

                //Campos Pestaña Nómina
                case "TxtPrm_Nomina_IntInTerValo":
                    setTimeout(function () { $('input[accesskey="TxtPrm_Nomina_IntPeriodosNom"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Nomina_IntPeriodosNom":
                    setTimeout(function () { $('input[accesskey="TxtPrm_Nomina_IntDecimalesNom"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Nomina_IntDecimalesNom":
                    setTimeout(function () { $('#txt_filtro_NominaIntFormatoDocumentoNom').focus(); }, intervalo_cambio);
                    break;

                case "txt_filtro_NominaIntFormatoDocumentoNom":
                    setTimeout(function () { $('input[accesskey="TxtPrm_Nomina_StrFormatoCantidadN"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Nomina_StrFormatoCantidadN":
                    setTimeout(function () { $('input[accesskey="TxtPrm_Nomina_StrFormatoValorN"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtPrm_Nomina_StrFormatoValorN":
                    CambiarTabNomina("Conceptos");
                    setTimeout(function () { $('#txt_filtro_NominaStrConceptoBasico').focus(); }, intervalo_cambio);
                    break;

                //case "txt_filtro_NominaStrConceptoBasico":
                //    setTimeout(function () { $('#txt_filtro_NominaStrConceptoBasicoTurno').focus(); }, intervalo_cambio);
                //    break;

                case "TxtPrm_Nomina_StrConceptoApoyoSostenimiento":
                    if ($rootScope.Edicion > 1) {
                        CambiarTab("Pos");
                        //setTimeout(function () { $('#TxtParametrosGenerales_Pos_Formato').focus(); }, intervalo_cambio);
                        envia_foco_al_siguiente_campo(1053254)
                        break;
                    } else {
                        CambiarTab("Mensajes");
                        break;
                    }


                case "TxtParametrosGenerales_Pos_IntTempxUsuario":
                    if ($rootScope.Edicion > 1) {
                        setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Pos_IntPBalanza"]').focus(); }, intervalo_cambio);
                        break;
                    } else if ($rootScope.Edicion == 1) {
                        $("#TxtParametrosGenerales_Pos_IntTempxUsuario").dxCheckBox({ tabIndex: 105328001 });
                        CambiarTab("Defecto");
                        setTimeout(function () { $('#txt_filtro_PG_TipoTercero').focus(); }, intervalo_cambio);
                        break;
                    }


                case "TxtParametrosGenerales_Pos_Parametro1":
                    setTimeout(function () { $('input[accesskey="TxtParametrosGenerales_Pos_Parametro2"]').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Pos_Parametro2":
                    if ($rootScope.Edicion > 1) {
                        envia_foco_al_siguiente_campo(10532422)
                    } else {
                        CambiarTab("Defecto");
                        setTimeout(function () { $('#txt_filtro_PG_TipoTercero').focus(); }, intervalo_cambio);
                    }
                    break;

                case "TxtParametrosGenerales_Pos_Formato":
                    $("#TxtParametrosGenerales_Pos_IntTempxUsuario").dxCheckBox({ tabIndex: 10532172 });
                    setTimeout(function () { $('#TxtParametrosGenerales_Pos_IntTempxUsuario').focus(); }, intervalo_cambio);
                    break;

                case "TxtParametrosGenerales_Pos_IntPBalanza":
                    envia_foco_al_siguiente_campo(10532173)
                    break;

                case "TxtParametrosGenerales_Pos_IntPBalanzaBs":
                    envia_foco_al_siguiente_campo(10532174)
                    break;

                case "TxtParametrosGenerales_Pos_IntPBalanzaBDatos":
                    envia_foco_al_siguiente_campo(10532175)
                    break;

                case "TxtParametrosGenerales_Pos_IntPBalanzaParidad":
                    envia_foco_al_siguiente_campo(10532176)
                    break;

                case "TxtParametrosGenerales_Pos_IntPBalanzaBParada":
                    CambiarTab("CRM");
                    envia_foco_al_siguiente_campo(10532177)
                    break;


                case "txtPG_TarifaIva":
                    if ($rootScope.Edicion < 1) {
                        CambiarTab("Mensajes");
                        break;
                    } else {
                        envia_foco_al_siguiente_campo(105328023)
                        break;
                    }

                case "txtPG_FormasDePagoDef":
                    if ($rootScope.Edicion >= 1) {
                        CambiarTab("Mensajes");
                        break;
                    }

                //Campos defecto CRM
                case "txtCRM_TblActividadDef":
                    envia_foco_al_siguiente_campo(10532891)
                    break;
                case "txtCRM_TblCausasDef":
                    setTimeout(function () { $('#txtCRM_TblDiagnosticosDef').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblDiagnosticosDef":
                    setTimeout(function () { $('#txtCRM_TblTiposEventoDef').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblTiposEventoDef":
                    setTimeout(function () { $('#txtCRM_TblNivelEventoDef').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblNivelEventoDef":
                    setTimeout(function () { $('#txtCRM_TblEstadosDef').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblEstadosDef":
                    setTimeout(function () { $('#txtCRM_TblReferenciasDef').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblReferenciasDef":
                    setTimeout(function () { $('#txtCRM_TblEstadosCierre').focus(); }, intervalo_cambio);
                    break;
                case "txtCRM_TblEstadosCierre":
                    setTimeout(function () { $('#TxtParametrosGenerales_ValidaCaso').focus(); }, intervalo_cambio);
                    break;
                case "TxtParametrosGenerales_ValidaCaso":
                    if ($rootScope.Edicion > 1) {
                        $("#TxtParametrosGenerales_ValidaCaso").dxCheckBox({ tabIndex: 105328001 });
                        CambiarTab("Defecto");
                        setTimeout(function () { $('#txt_filtro_PG_TipoTercero').focus(); }, intervalo_cambio);
                        break;
                    }

                default:
                //CambiarTab("General", $rootScope.Edicion);
                //setTimeout(function () { $('#TxtPrm_General_IntModoGral').focus(); }, intervalo_cambio);
                //break;
            }
        }

        $scope.TeclaEnterComboConCtrl = function (campo) {
            if (funcion_formulario == "Editar")
                TeclaEnterParametrosGenerales("txt_filtro_" + campo);
        }

    }, function (response) {
    });

    /* PESTAÑA POS */
    ConsultarPendientes(true)

    function ConsultarPendientes(inhabilitar_grid) {

        Agregar = true;
        Editar = true;
        Eliminar = true;

        $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid({
            disabled: inhabilitar_grid,
            height: 217,
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Pendientes/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Pendientes/Insertar',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Pendientes/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Pendientes/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            paging: {
                pageSize: 10000
            },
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
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserted: function (e) {
                $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid({ focusedRowKey: "" });
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdated: function (e) {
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
                            filtro_sec = "";
                            $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid("instance").refresh();
                        }
                    }
                },
                    {
                        location: "before",
                        widget: "dxButton",
                        options: {
                            icon: "clock", elementAttr: { title: "Generar Temporales" },
                            text: "Generar Temporales",
                            onClick: function () {
                                popup_generar_temporales.show();
                            }
                        }
                    })
            },
            columns: [
                {
                    caption: 'IntEmpresa',
                    dataField: 'IntEmpresa',
                    visible: false
                },
                {
                    caption: 'Documento',
                    dataField: 'IntDocumento',
                    editorType: 'dxNumberBox',
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    },
                    {
                        type: 'custom',
                        validationCallback: function (e) {
                            return e.value < 0;
                        },
                        message: 'Solo se permiten valores negativos.',
                    }],
                },
                {
                    caption: 'IntAsignado',
                    dataField: 'IntAsignado',
                    visible: false
                },

            ]
        });


        const popup_generar_temporales = $('#ParametrosGenerales_modal_Temporales').dxPopup({
            width: 300,
            height: 150,
            container: '.content-wrapper',
            showTitle: true,
            title: 'Generar Temporales',
            visible: false,
            dragEnabled: false,
            hideOnOutsideClick: false,
            showCloseButton: true,
            onShown(e) {
                $("#PG_GenerarTemporales_Cantidad").dxNumberBox({
                    min: 0,

                    tabIndex: 47145801,
                    label: "Cantidad",
                    value: '',
                    format: {
                        type: "fixedPoint",
                        precision: 0
                    },
                    onValueChanged(e) {
                        if (e.value > 50) {
                            e.component.option("value", 50);
                            DevExpress.ui.notify("Solo se permite generar máximo 50", "warning", 3000);
                        }
                        if (e.value < 0) {
                            e.component.option("value", 0);
                            DevExpress.ui.notify("El mínimo es 0", "warning", 3000);
                        }
                    }
                }).dxValidator({
                    validationRules: [
                        { type: "range", min: 0, max: 50, message: "Solo se permite máximo el valor 50" }
                    ]
                });

                $("#Btn_GenerarTemporales_Aceptar").dxButton({
                    tabIndex: 47145802,
                    icon: "check",
                    text: "Aceptar",
                    type: "success",
                    onClick: function (e) {
                        popup_generar_temporales.hide();
                        var cantidad_genTemp = $("#PG_GenerarTemporales_Cantidad").dxNumberBox('instance').option('value');
                        if (cantidad_genTemp != 0 && cantidad_genTemp != '' && cantidad_genTemp != null) {
                            SrvParametrosGenerales.InsertarTempMasivo(cantidad_genTemp).then(function (resp) {
                                $("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid("instance").refresh();
                            }).catch(function (error) {
                                DevExpress.ui.notify(error, 'warning', 3000);
                            });
                        } else {
                            $("#PG_GenerarTemporales_Cantidad").dxNumberBox({ value: '' });
                        }
                    },
                });

                $("#Btn_GenerarTemporales_Cerrar").dxButton({
                    tabIndex: 47145803,
                    icon: "close",
                    text: "Cerrar",
                    type: "danger",
                    onClick: function (e) {
                        popup_generar_temporales.hide();
                        $("#PG_GenerarTemporales_Cantidad").dxNumberBox({ value: '' });
                    },
                });

                $("#PG_GenerarTemporales_Cantidad").dxNumberBox('instance').focus();
            }
        }).dxPopup('instance');
    }

    /*PESTAÑA CORREOS*/
    Maestro_Correos_Obtener(true);

    function Maestro_Correos_Obtener(inhabilitar_grid) {
        $("#ParametrosGeneralesCorreos").dxDataGrid({});
        Correos_Storage = [];
        AlmacenCorreos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Correos_Storage,
            onPush: function (changes) {
                $("#ParametrosGeneralesCorreos").dxDataGrid("instance").refresh();
            },
        });

        SrvCorreos.ObtenerTodo().then(function (response) {
            SrvCorreos.ObtenerTiposCorreo().then(function (data) {
                Tipos_Correo = data;
                $rootScope.ConsultarCorreos(response, inhabilitar_grid);
            });
        });
    }

    $rootScope.CargarCorreos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Correos_Storage = d;
                AlmacenCorreos.push([{ type: "insert", data: Correos_Storage }]);
            });
        }
    }

    $rootScope.ConsultarCorreos = function (data, inhabilitar_grid) {
        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar
        data = data.Datos;
        Correos = data;
        $rootScope.CargarCorreos(Correos);

        $("#ParametrosGeneralesCorreos").dxDataGrid({
            disabled: inhabilitar_grid,
            dataSource: {
                store: AlmacenCorreos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            editing: {
                mode: "row",
                allowUpdating: Editar,
                allowAdding: Agregar,
                allowDeleting: Eliminar,
                useIcons: true,
                "texts": {
                    addRow: "Agregar",
                    cancelAllChanges: "Descartar",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Desea eliminar el registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Guardar",
                    saveRowChanges: "Guardar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar"
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            //columnMinWidth: 70,
            //columnAutoWidth: true,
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
            onRowInserted: function (e) {
                var ObjCorreos = ({
                    IdSeguridad: e.data.IdSeguridad,
                    StrtipoCorreo: e.data.StrtipoCorreo,
                    StrMailEnvio: e.data.StrMailEnvio,
                    StrMailEnvioNombre: e.data.StrMailEnvioNombre,
                    StrCuentaEnvio: e.data.StrCuentaEnvio,
                    StrMailEnvioCCO: e.data.StrMailEnvioCCO,
                });

                SrvCorreos.Guardar(ObjCorreos).then(function (data) {
                    var nuevoCorreos = [{
                        IdSeguridad: data.Datos.IdSeguridad,
                        StrMailEnvio: data.Datos.StrMailEnvio,
                        StrMailEnvioNombre: data.Datos.StrMailEnvioNombre,
                        StrCuentaEnvio: data.Datos.StrCuentaEnvio,
                        StrMailEnvioCCO: data.Datos.StrMailEnvioCCO,
                    }];

                    $rootScope.CargarCorreos(nuevoCorreos);

                });
            },
            //Actualizar
            onRowUpdating: function (e) {
                var ObjCorreosActualizar = ({
                    StrMailEnvio: (e.newData.StrMailEnvio == undefined) ? e.oldData.StrMailEnvio : e.newData.StrMailEnvio,
                    StrMailEnvioNombre: (e.newData.StrMailEnvioNombre == undefined) ? e.oldData.StrMailEnvioNombre : e.newData.StrMailEnvioNombre,
                    StrCuentaEnvio: (e.newData.StrCuentaEnvio == undefined) ? e.oldData.StrCuentaEnvio : e.newData.StrCuentaEnvio,
                    StrMailEnvioCCO: (e.newData.StrMailEnvioCCO == undefined) ? e.oldData.StrMailEnvioCCO : e.newData.StrMailEnvioCCO,
                });

                SrvCorreos.Editar(e.key, ObjCorreosActualizar).then(function (data) {

                    var CorreosActualizado = {
                        StrMailEnvio: data.Datos.StrMailEnvio,
                        StrMailEnvioNombre: data.Datos.StrMailEnvioNombre,
                        StrCuentaEnvio: data.Datos.StrCuentaEnvio,
                        StrMailEnvioCCO: data.Datos.StrMailEnvioCCO,
                    }

                    AlmacenCorreos.push([{
                        type: "update",
                        key: data.Datos.IdSeguridad,
                        data: CorreosActualizado
                    }]);


                });
            },
            //Eliminar
            onRowRemoved: function (e) {
                SrvCorreos.Eliminar(e.data.IdSeguridad).then(function (Data) {
                    AlmacenCorreos.push([{
                        type: "remove",
                        key: Data.IdSeguridad
                    }]);
                });
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: {
                            title: "Actualizar"
                        },
                        onClick: function () {
                            Maestro_Correos_Obtener();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: "Tipo",
                    dataField: "StrtipoCorreo",
                    width: "15%",
                    validationRules: [{ type: "required", message: 'Dese seleccionar el tipo de correo', }],
                    lookup: {
                        dataSource: Tipos_Correo,
                        displayExpr: "StrDescripcion",
                        valueExpr: "StrIdTipoCorreo"
                    },
                }, {
                    caption: "Email Remite",
                    dataField: "StrMailEnvio",
                    dataType: "string",
                    width: "20%",
                }, {
                    caption: "Nombre Remite",
                    dataField: "StrMailEnvioNombre",
                    dataType: "string",
                    width: "15%",
                }, {
                    caption: "Cuenta",
                    dataField: "StrCuentaEnvio",
                    dataType: "string",
                    width: "20%",
                }, {
                    caption: "Email CCO",
                    dataField: "StrMailEnvioCCO",
                    dataType: "string",
                    width: "20%",
                },
            ]
        });

        $("#ParametrosGeneralesCorreos").dxDataGrid("instance").refresh();
    }


    /*PESTAÑA PLANTILLAS*/
    Maestro_PlantillasCorreo_Obtener(true);

    function Maestro_PlantillasCorreo_Obtener(inhabilitar_grid) {
        $("#gridParametrosGeneralesPlantillas").dxDataGrid({});
        PlantillasCorreo_Storage = [];
        AlmacenPlantillasCorreo = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: PlantillasCorreo_Storage,
            onPush: function (changes) {
                $("#gridParametrosGeneralesPlantillas").dxDataGrid("instance").refresh();
            },
        });
        SrvDatosFijos.ConsultarPlantillaCorreo().then(function (data) {
            Tipos_Planilla_Correos = data;
            SrvPlantillasCorreo.ObtenerTodo().then(function (response) {
                $rootScope.ConsultarPlantillasCorreo(response, inhabilitar_grid);
            });
        });
    }

    $rootScope.CargarPlantillasCorreo = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                PlantillasCorreo_Storage = d;
                AlmacenPlantillasCorreo.push([{ type: "insert", data: PlantillasCorreo_Storage }]);
            });
        }
    }

    $rootScope.ConsultarPlantillasCorreo = function (data, inhabilitar_grid) {
        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;
        data = data.Datos;
        PlantillasCorreo = data;

        $rootScope.CargarPlantillasCorreo(PlantillasCorreo);

        $("#gridParametrosGeneralesPlantillas").dxDataGrid({
            disabled: inhabilitar_grid,
            dataSource: {
                store: AlmacenPlantillasCorreo,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            editing: {
                mode: "row",
                allowUpdating: Editar,
                allowAdding: Agregar,
                allowDeleting: Eliminar,
                useIcons: true,
                "texts": {
                    addRow: "Agregar",
                    cancelAllChanges: "Descartar",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Desea eliminar el registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Guardar",
                    saveRowChanges: "Guardar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar"
                },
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
            onRowInserted: function (e) {

                var ObjCorreos = ({
                    IdSeguridad: e.data.IdSeguridad,
                    IntTipoPlantilla: e.data.IntTipoPlantilla,
                    StrTitulo: e.data.StrTitulo,
                    StrMensaje: e.data.StrMensaje,
                });

                SrvPlantillasCorreo.Guardar(ObjCorreos).then(function (data) {
                    var nuevoCorreos = [{
                        IdSeguridad: data.Datos.IdSeguridad,
                        IntTipoPlantilla: data.Datos.IntTipoPlantilla,
                        StrTitulo: data.Datos.StrTitulo,
                        StrMensaje: data.Datos.StrMensaje,
                    }];

                    $rootScope.CargarPlantillasCorreo(nuevoCorreos);

                }).catch(Maestro_PlantillasCorreo_Obtener(false));
            },
            //Actualizar
            onRowUpdating: function (e) {

                var ObjCorreosPlantillaActualizar = ({
                    IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,
                    IntTipoPlantilla: (e.newData.IntTipoPlantilla == undefined) ? e.oldData.IntTipoPlantilla : e.newData.IntTipoPlantilla,
                    StrTitulo: (e.newData.StrTitulo == undefined) ? e.oldData.StrTitulo : e.newData.StrTitulo,
                    StrMensaje: (e.newData.StrMensaje == undefined) ? e.oldData.StrMensaje : e.newData.StrMensaje,
                });

                SrvPlantillasCorreo.Editar(ObjCorreosPlantillaActualizar).then(function (data) {

                    var CorreosPlantillaActualizado = {
                        IdSeguridad: data.Datos.IdSeguridad,
                        IntTipoPlantilla: data.Datos.IntTipoPlantilla,
                        StrTitulo: data.Datos.StrTitulo,
                        StrMensaje: data.Datos.StrMensaje,
                    }

                    AlmacenPlantillasCorreo.push([{
                        type: "update",
                        key: data.Datos.IdSeguridad,
                        data: CorreosPlantillaActualizado,
                    }]);

                }).catch(Maestro_PlantillasCorreo_Obtener(false));
            },
            //Eliminar
            onRowRemoved: function (e) {
                SrvPlantillasCorreo.Eliminar(e.data.IdSeguridad).then(function (Data) {
                    AlmacenPlantillasCorreo.push([{
                        type: "remove",
                        key: Data.IdSeguridad
                    }]);
                });
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: {
                            title: "Actualizar"
                        },
                        onClick: function () {
                            Maestro_PlantillasCorreo_Obtener(false);
                        }
                    }
                })
            },
            columns: [
                {
                    caption: "Plantilla",
                    dataField: "IntTipoPlantilla",
                    width: "10%",
                    validationRules: [{ type: "required", message: 'Dese seleccionar el tipo de plantilla', }],
                    lookup: {
                        dataSource: Tipos_Planilla_Correos,
                        displayExpr: "Descripcion",
                        valueExpr: "Codigo"
                    },
                },
                {
                    caption: "Título",
                    dataField: "StrTitulo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Mensaje",
                    dataField: "StrMensaje",
                    dataType: "string",
                    width: "60%",
                },
            ]
        });

        $("#gridParametrosGeneralesPlantillas").dxDataGrid("instance").refresh();
    }

});

//function TeclaEnterContableIntFormatoDocumentoCon() {
//    angular.element('#ParametrosGeneralesController').scope().TeclaEnterComboConCtrl("ContableIntFormatoDocumentoCon");
//}

function TeclaEnterNominaIntFormatoDocumentoNom() {
    angular.element('#ParametrosGeneralesController').scope().TeclaEnterComboConCtrl("NominaIntFormatoDocumentoNom");
}

//function TeclaEnterNominaStrConceptoApoyoSostenimiento() {
//    console.log("3");
//    angular.element('#ParametrosGeneralesController').scope().TeclaEnterComboConCtrl("NominaStrConceptoApoyoSostenimiento");
//}

//function TeclaEnterPG_Tarifa() {
//    console.log("4");

//    try {
//        angular.element('#ParametrosGeneralesController').scope().TeclaEnterComboConCtrl("PG_Tarifa");
//    } catch (e) {

//    }
//}



var datos_modo_contable = [
    { Codigo: 0, Descripcion: 'Solo PCGA', },
    { Codigo: 1, Descripcion: 'Solo NIIF', },
    { Codigo: 2, Descripcion: 'Mixto', },
];

var datos_intervalo_nomina = [
    { Codigo: 0, Descripcion: 'Semanal', disabled: true },
    { Codigo: 1, Descripcion: 'Decadal', disabled: false },
    { Codigo: 2, Descripcion: 'Catorcenal', disabled: true },
    { Codigo: 3, Descripcion: 'Quincenal', disabled: false },
    { Codigo: 4, Descripcion: 'Mensual', disabled: false },
];


///HAPPGI PLUS

var datos_valuacion = [
    { Codigo: 0, Descripcion: 'Promedio ponderado', },
    { Codigo: 1, Descripcion: 'Último costo', },
];

var datos_costeo = [
    { Codigo: 0, Descripcion: 'Desactivo', },
    { Codigo: 1, Descripcion: 'Registro', },
    { Codigo: 2, Descripcion: 'Documento', },

];

var datos_FormaCartera = [
    { Codigo: 0, Descripcion: 'General', },
    { Codigo: 1, Descripcion: 'Cuotas', },
    { Codigo: 2, Descripcion: 'Grupo', },
    { Codigo: 3, Descripcion: 'Tipo', },

];

var datos_controlDias = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },

];

var datos_control = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },

];

var datos_redondear = [
    { Codigo: 0, Descripcion: '0', },
    { Codigo: 1, Descripcion: '100', },
    { Codigo: 2, Descripcion: '1.000', },
    { Codigo: 3, Descripcion: '10.000', },
];

var datos_colorEstado = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 1, Descripcion: 'Estado', },
    { Codigo: 2, Descripcion: 'Prioridad', },
];


/// PARAMETROS
var MuestraLabelDoc = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 1, Descripcion: 'dato 1', },
    { Codigo: 2, Descripcion: 'dato 2', },
    { Codigo: 3, Descripcion: 'dato 3', },
    { Codigo: 6, Descripcion: 'Parametro 1', },
];

var ListaPreciosF4 = [
    { Codigo: 1, Descripcion: 'Precio 1', },
    { Codigo: 2, Descripcion: 'Precio 2', },
    { Codigo: 3, Descripcion: 'Precio 3', },
    { Codigo: 4, Descripcion: 'Precio 4', },
    { Codigo: 5, Descripcion: 'Precio 5', },
    { Codigo: 6, Descripcion: 'Precio 6', },
    { Codigo: 7, Descripcion: 'Precio 7', },
    { Codigo: 8, Descripcion: 'Precio 8', },
];

var ListaCampo1F6 = [
    { Codigo: 1, Descripcion: 'Costo', },
    { Codigo: 2, Descripcion: 'Parametro1', },
    { Codigo: 3, Descripcion: 'Ubicacion', },
    { Codigo: 4, Descripcion: 'Dato1', },
    { Codigo: 5, Descripcion: 'Dato2', },
];

var ListaCampo2F6 = [
    { Codigo: 1, Descripcion: 'Dato1', },
    { Codigo: 2, Descripcion: 'Dato2', },
    { Codigo: 3, Descripcion: 'Dato3', },
    { Codigo: 4, Descripcion: 'Dato4', },
    { Codigo: 5, Descripcion: 'Utilidad', },
    { Codigo: 6, Descripcion: 'Ubicacion', },
];

const datos_ParGen_intMesesEliminacionAu = [
    { Codigo: 1, Descripcion: '1', },
    { Codigo: 2, Descripcion: '2', },
    { Codigo: 3, Descripcion: '3', },
    { Codigo: 4, Descripcion: '4', },
    { Codigo: 5, Descripcion: '5', },
    { Codigo: 6, Descripcion: '6', },
];

//var datos_ParGen_IntPhTerceroAux = [
//{ ID: 0, Descripcion: 'Propietario' },
//{ ID: 1, Descripcion: 'Arrendatario' },
//{ ID: 2, Descripcion: 'Administrador' },
//{ ID: 3, Descripcion: 'Representante' },
//{ ID: 4, Descripcion: 'Delegado' },
//];

//var datos_ParGen_IntIncentivoModo = [
//{ ID: 0, Descripcion: 'Día' },
//{ ID: 1, Descripcion: 'Semana' },
//];

//var datos_ParGen_IntPh = [
//{ ID: 0, Descripcion: 'Ninguna' },
//{ ID: 1, Descripcion: 'PH' },
//{ ID: 2, Descripcion: 'EDS' },
//];

var ListaPuertosBalanzas = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 1, Descripcion: 'Com1', },
    { Codigo: 2, Descripcion: 'Com2', },
    { Codigo: 3, Descripcion: 'Com3', },
    { Codigo: 4, Descripcion: 'Com4', },
];

var ListaBitsBalanzas = [
    { Codigo: 4800, Descripcion: '4800', },
    { Codigo: 9600, Descripcion: '9600', },
    { Codigo: 14400, Descripcion: '14400', },
    { Codigo: 19200, Descripcion: '19200', },
    { Codigo: 38400, Descripcion: '38400', },
];

var ListaBitDatosBalanzas = [
    { Codigo: 7, Descripcion: '7', },
    { Codigo: 8, Descripcion: '8', },
];

var ListaParidadBalanzas = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 1, Descripcion: 'Impar', },
    { Codigo: 2, Descripcion: 'Par', },
    { Codigo: 3, Descripcion: 'Marca', },
    { Codigo: 4, Descripcion: 'Espacio', },
];

var ListaBitParadaBalanzas = [
    { Codigo: 1, Descripcion: '1', },
    { Codigo: 2, Descripcion: '2', },
];
