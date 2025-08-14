using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class ParametrosGeneralesApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Parametros;
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConParametrosGenerales; //Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.ParametrosGeneralesNom; // Permiso de Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosParametros;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmParametros;//Permiso CRM
					break;
				case 28:
					CodigoOpcion = CodigosPermisos.WmsParametros;//Permiso WMS
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Parametros; //Permiso administrativo
                    break;
            }
        }

        #region Consultar

        // GET: api/EmpresasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ParametrosGenerales/Consultar")]
        public HttpResponseMessage Consultar()
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                if (empresa == null)
                    empresa = _empresa.Consultar().OrderBy(x => x.IntIdEmpresa).FirstOrDefault();

                Ctrl_Permisos clase_permisos = new Ctrl_Permisos(auth);
                PermisoUsuario opcion_usuario = new PermisoUsuario();
                opcion_usuario = clase_permisos.ConsultarPorUsuario(auth.App_Usuario, CodigoOpcion).FirstOrDefault();

                object resultado = new
                {
                    Ingresar = (opcion_usuario != null) ? opcion_usuario.Ingresar : false,
                    Editar = (opcion_usuario != null) ? opcion_usuario.Editar : false,
                    Eliminar = (opcion_usuario != null) ? opcion_usuario.Eliminar : false,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = (empresa != null) ? Convertir(empresa) : null
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        #endregion


        #region Actualizar

        [JwtAuthentication]
        [HttpPut]
        [Route("api/ParametrosGenerales/Actualizar")]
        public HttpResponseMessage Actualizar(TblEmpresas TblEmpresa)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(auth);
                TblEmpresa.IntIdEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                TblEmpresas empresa = _empresa.ActualizarParametros(TblEmpresa);

                Cl_FuncionesBDErp _ctrl_funbderp = new Cl_FuncionesBDErp(auth);
                _ctrl_funbderp.CrearQryBd(true);

                //Proceso para actualizar los parametros en tblopciones para gestionar el menu
                try
                {
                    Ctrl_TblOpcion _opciones = new Ctrl_TblOpcion(auth);

                    ///Administrativo Producto
                    TblOpciones opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro1);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro2);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro3);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro3;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro4);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro4;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro5);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro5;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.ProdParametro6);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro6;
                        _opciones.ActualizarOpcion(opcion);
                    }

                    //Administrativo Tercero
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.Parametro1Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.Parametro2Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.Parametro3Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro3;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.Parametro4Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro4;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(auth.App_Codigo, CodigosPermisos.Parametro5Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro5;
                        _opciones.ActualizarOpcion(opcion);
                    }


                    //POS Producto
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosProdParametro1);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosProdParametro2);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosProdParametro3);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrProductoParametro3;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    //POS Parametro POS
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosParametro1Pos);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrPOSParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosParametro2Pos);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrPOSParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }


                    //Parametro 1 de Tercero POS
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosParametro1Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }

                    //Localizacion -> Parametro 1 documento
                    opcion = _opciones.ObtenerOpcion(26, CodigosPermisos.PosDocParametro1);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrDocParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }


                    // CRM Tercero
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro1Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro2Tercero);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrTerceroParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }

                    // CRM Parámetros
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro1);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrCrmParametro1;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro2);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrCrmParametro2;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro3);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrCrmParametro3;
                        _opciones.ActualizarOpcion(opcion);
                    }
                    opcion = _opciones.ObtenerOpcion(27, CodigosPermisos.CrmParametro4);
                    if (opcion != null)
                    {
                        opcion.Descripcion = empresa.StrCrmParametro4;
                        _opciones.ActualizarOpcion(opcion);
                    }
                }
                catch (Exception)
                {
                }
                ///Fin de actualizacion de esos parametros


                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = Convertir(empresa)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion

        #region Actualizar_EmpresasFormato
        [JwtAuthentication]
        [HttpPut]
        [Route("api/ParametrosGenerales/Actualizar_EmpresasFormato")]
        public HttpResponseMessage Actualizar_EmpresasFormato(TblEmpresasCamposFormato TblEmpresasCamposFormato)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_EmpresasFormato _empresaFormato = new Ctrl_EmpresasFormato(auth);

                TblEmpresasCamposFormato.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                TblEmpresasCamposFormato empresa = _empresaFormato.Actualizar(TblEmpresasCamposFormato);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,

                    empresa.IntEmpresa,
                    empresa.StrCampo1,
                    empresa.StrCampo2

                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion

        private static object Convertir(TblEmpresas d)
        {

            if (d.TblEmpresasCamposFormato == null)
            {
                TblEmpresasCamposFormato EmpresasCamposFormato = new TblEmpresasCamposFormato();
                d.TblEmpresasCamposFormato = EmpresasCamposFormato;
            }

            object resultado = new
            {
                d.BitAgrupaSeccion,
                d.BitAutoGuardar,
                d.BitConsultaInactivos,
                d.BitEdadXFDoc,
                d.BitImagenesM,
                d.BitMaximizaConsulta,
                d.BitProductoConsultaCodAlt,
                d.BitTerceroConsultaDato1,
                d.CausacionImpuestos,
                d.DatFechaAct,
                d.DatFechaExoneracion,
                d.DatFechaSmart,
                d.FotoAgenda,
                d.IntAbreCajaF9,
                d.IntActualizaConPrecio1,
                d.IntActualizaCupo,
                d.IntActualizaPrecio1,
                d.IntActualizaPrecioAuto,
                d.IntActualizaValorConBase,
                d.IntAgrupaCarteraCxP,
                d.IntAjustaDias,
                d.IntAnchoProducto,
                d.IntAnularImpreso,
                d.IntApl1,
                d.IntApl2,
                d.IntApl3,
                d.IntApl4,
                d.IntApl5,
                d.IntAportesSLN,
                d.IntAutoRetenedor,
                d.IntBloqueoDocumentoInterfaz,
                d.IntBusquedaCodigo,
                d.IntCalculaCartera,
                d.IntCalculaInteres,
                d.IntCapturaPuertoLpt1,
                d.IntCargaVac,
                d.IntCargaVisible,
                d.IntCartera6Col,
                d.IntCarteraPlazoMayor0,
                d.IntCasoAuto,
                d.IntCasoValidaContrato,
                d.IntCausacionClaseEnDetalle,
                d.IntCCosto0,
                d.IntCesantiasAuxTte,
                d.IntCodeudor,
                d.IntColorEstado,
                d.IntColorSmart,
                d.IntComisionFechaVence,
                d.IntComisionRecProC,
                d.IntConcatenaNombreTercero,
                d.IntConCuadra,
                d.IntControlCupoCartera,
                d.IntControlDiasCartera,
                d.IntControlTrTipoTercero,
                d.IntControlTrUsuario,
                d.IntCorreoPos,
                d.IntCostoConIva,
                d.IntCostoLote,
                d.IntCrmManejaVersion,
                d.IntCtlExistenciasPedidos,
                d.IntCuentaDia31Vac,
                d.IntCupoXDependencia,
                d.IntCursorDetalle,
                d.IntDecimalesAdm,
                d.IntDecimalesAdmD,
                d.IntDecimalesCan,
                d.IntDecimalesCon,
                d.IntDecimalesInterfaz,
                d.IntDecimalesNom,
                d.IntDecimalesPorcentaje,
                d.IntDecimalesPrecio,
                d.IntDecimalesVotos,
                d.IntDeduccionRteFte,
                d.IntDefaultReg,
                d.IntDescLista,
                d.IntDescuadreInterfaz,
                d.IntDestajo,
                d.IntDiasBloqueoCartera,
                d.IntDiasCopia,
                d.IntDiasEGInicial,
                d.IntDiasLote,
                d.IntDiasPorCuota,
                d.IntDigitosPlanContable,
                d.IntDocConsultaXUsuario,
                d.IntDocControlUbicacion,
                d.IntDocumentosGrabarAlImprimir,
                d.IntDocVal1,
                d.IntDocVal2,
                d.IntDocVal3,
                d.IntDocVal4,
                d.IntDocValST,
                d.IntEanLoteAuto,
                d.IntEdiCambiaPrecio,
                d.IntEdiCantidadPedido,
                d.IntEdiDocPedido,
                d.IntEnsambleRecalculaCosto,
                d.IntEnsambleRecalculaPrecio,
                d.IntExoneracionParaf,
                d.IntExportarAlImprimir,
                d.IntF6TodasListas,
                d.IntF8SoloBodega,
                d.IntFactorLote,
                d.IntFecha1,
                d.IntFecha2,
                d.IntFecha3,
                d.IntFecha4,
                d.IntFechaActualDoc,
                d.IntFechaLote,
                d.IntFestivosVacComp,
                d.IntFestivoVacaciones,
                d.IntFormaCarteraCXP,
                d.IntFormaCosteo,
                d.IntFormaReliquida,
                d.IntFormatoCertificadoLab,
                d.IntFormatoCesantias,
                d.IntFormatoCesantiasAnt,
                d.IntFormatoChequeo,
                d.IntFormatoDocumentoCaso,
                d.IntFormatoDocumentoCon,
                d.IntFormatoDocumentoNom,
                d.IntFormatoLiquidacionDef,
                d.IntFormatoPrima,
                d.IntFormatoProducto,
                d.IntFormatoRetiroPos,
                d.IntFormatoSaldoContable,
                d.IntFormatoTercero,
                d.IntFormatoTerceroPuntos,
                d.IntFormatoTraslado,
                d.IntFormatoVotosPh,
                d.IntFormulasLiqDef,
                d.IntGranContribuyente,
                d.IntGridAltoAnchar,
                d.IntGridAltoFila,
                d.IntGridAltoTit,
                d.IntGridColorImpar,
                d.IntGridColorPar,
                d.IntIAD1,
                d.IntIbcVacacionesMes,
                d.IntIdEmpresa,
                d.IntIdentificacionAlt,
                d.IntImagenes,
                d.bitEliminaAuditoria,
                d.IntMesesEliminacionAu,
                d.IntImportarInterfaz,
                d.IntImpresionPos,
                d.IntImprimeComisionCero,
                d.IntIncentivoModo,
                d.IntIncentivoPorDia,
                d.IntIncentivoPorFestivo,
                d.IntOperacionIncentivo,
                d.TblIncentivoProducto,
                d.IntIncluyeDescuentoEnCosto,
                d.IntIndirectosXtercero,
                d.IntInfColumna1,
                d.IntInfColumna1_1,
                d.IntInfColumna2,
                d.IntInfColumna2_1,
                d.IntInfColumna3,
                d.IntInfColumna3_1,
                d.IntInfColumna4,
                d.IntInfColumna4_1,
                d.IntInfColumna5,
                d.IntInfColumna5_1,
                d.IntInfColumna6,
                d.IntInfUtilidad,
                d.IntIniciaCarteraPeriodo,
                d.IntInteresesEnTotal,
                d.IntInteresesPagos,
                d.IntInteresesXFraccion,
                d.IntInterfazCajon,
                d.IntInterfazLinea,
                d.IntInTerValo,
                d.IntInvColor,
                d.IntInventarioLote,
                d.IntInventarioPeriodico,
                d.IntInvTalla,
                d.IntKardexAut,
                d.IntLabel1Doc,
                d.IntLabel2Doc,
                d.IntLabel3Doc,
                d.IntLey1429,
                d.IntLey1604,
                d.IntLiqPorFecha,
                d.IntLogo,
                d.IntLogoPantalla,
                d.IntlOrdenaDocumento,
                d.IntMaestrosMemoria,
                d.IntManejaMesas,
                d.IntManPresupuesto,
                d.IntManSerie,
                d.IntMargenDer,
                d.IntMargenInf,
                d.IntMargenIzq,
                d.IntMargenSup,
                d.IntMensajeXDocumento,
                d.IntModFechas,
                d.IntModificaFPago,
                d.IntModoAutRemoto,
                d.IntModoGral,
                d.IntMostrarArbol,
                d.IntMostrarBanco,
                d.IntMostrarDetalle,
                d.IntMostrarFecVen,
                d.IntMostrarTransDoc,
                d.IntMovilCampo1,
                d.IntMovilCampo2,
                d.IntMovilCampo3,
                d.IntMovilCampo4,
                d.IntMuestraDocumento,
                d.IntNetearInforme,
                d.IntNitEnBeneficiario,
                d.IntNoManejaBasesReteFte,
                d.IntNoManejaBasesReteIva,
                d.IntNovedadesPeriodo,
                d.IntNuevoAlImprimir,
                d.IntOrdenaContable,
                d.IntPagaDia31Vac,
                d.IntPagosSinCartera,
                d.IntParam1ProductoAncho,
                d.IntParam1ProductoTercero,
                d.IntParam2ProductoAncho,
                d.IntParam3ProductoAncho,
                d.IntParam4ProductoAncho,
                d.IntParam5ProductoAncho,
                d.IntParam6ProductoAncho,
                d.IntParam7ProductoAncho,
                d.IntParam8ProductoAncho,
                d.IntParam9ProductoAncho,
                d.IntPBalanza,
                d.IntPBalanzaBDatos,
                d.IntPBalanzaBParada,
                d.IntPBalanzaBS,
                d.IntPBalanzaFactor,
                d.IntPBalanzaParidad,
                d.IntPBalanzaTipo,
                d.IntPCajon,
                d.IntPCajonBDatos,
                d.IntPCajonBParada,
                d.IntPCajonBS,
                d.IntPCajonParidad,
                d.IntPedidoCargaCeros,
                d.IntPedidoCargaCeros1,
                d.IntPedidoIgnoraNegativos,
                d.IntPedidoIniciaEnPeriodo,
                d.IntPedidoParcial,
                d.IntPedidosSoloSaldo,
                d.IntPedidosSoloTercero,
                d.IntPedidosXBodega,
                d.IntPedidosXColor,
                d.IntPedidosXDctoRef,
                d.IntPedidosXLote,
                d.IntPedidosXSerie,
                d.IntPedidosXSerie1,
                d.IntPedidosXTalla,
                d.IntPedidosXVinculado,
                d.IntPeriodosNom,
                d.IntPermiteDatoCero,
                d.IntPermiteDatoCeroTbl,
                d.IntPermiteValorPago,
                d.IntPesoLote,
                d.IntPh,
                d.IntInformacionXempresa,
                d.IntDecimalesEnsamble,
                d.IntCostoSaldoNegativo,
                d.IntInvUbicacion,
                d.IntCostoBodega,
                d.IntPhTerceroAux,
                d.IntPhTiempoAsamblea,
                d.IntSepararIntereses,
                d.IntFacturaxIva,
                d.IntPlantillaDefault,
                d.IntPlantillaEcomerce,
                d.IntPorPrecio2,
                d.IntPorPrecio3,
                d.IntPorPrecio4,
                d.IntPorPrecio5,
                d.IntPorPrecio6,
                d.IntPorPrecio7,
                d.IntPorPrecio8,
                d.IntPorUtilidadSobreVenta,
                d.IntPrimaAuxTte,
                d.IntProcesando,
                d.IntProcesaPEntradas,
                d.IntProcesosAdm,
                d.IntRecalculaVrUnitario,
                d.IntRecargoNovedad,
                d.IntRegimen,
                d.IntRegimenDef,
                d.IntReimprimir,
                d.IntReordenar,
                d.IntResp05,
                d.IntResp07,
                d.IntResp09,
                d.IntResp35,
                d.IntRestaNotasComisiones,
                d.IntRetencionporproducto,
                d.IntSaldoCero,
                d.IntSeguridadEnCampos,
                d.IntSeparaCartera,
                d.IntSeparaIva,
                d.IntSoloNetoCxC,
                d.IntSoloNetoCxP,
                d.IntSoloNetoInforme,
                d.IntSubCCosto0,
                d.IntSucursal0,
                d.IntTasaInteres,
                d.IntTercero2,
                d.IntTerceroAnchoDato0,
                d.IntTerceroAnchoDato1,
                d.IntTerceroAnchoDato2,
                d.IntTerceroAnchoDato3,
                d.IntTerceroAnchoDato4,
                d.IntTerceroAnchoDato5,
                d.IntTerceroAnchoDato6,
                d.IntTerceroAnchoDato7,
                d.IntTerceroAnchoDatoN1,
                d.IntTerceroAnchoDatoN2,
                d.IntTiempo,
                d.IntTiempoTareas,
                d.IntTiempoToken,
                d.IntTipoAportante,
                d.IntTipoArchivoPlano,
                d.IntTipoCartera,
                d.IntTipoPersona,
                d.IntTipoPersonaDef,
                d.IntTipoPuntos,
                d.IntTotalizaCantidad,
                d.IntTotalizaPedido,
                d.IntTotalizaXLinea,
                d.IntUbicacionLote,
                d.IntUltUbicacionLote,
                d.IntUsuarioLote,
                d.IntUtilidadA,
                d.IntUtilidadP,
                d.IntVacacionesNomina,
                d.IntVacAnticipadas,
                d.IntVacOtroPeriodo,
                d.IntVacPromBasico,
                d.IntValDep,
                d.IntValidaCosteoSalidas,
                d.IntValuacionInventario,
                d.IntVariableInventario,
                d.IntVendedor0,
                d.IntVisibleCodCom,
                d.IntVisibleCodEmp,
                d.IntVisibleDocTer,
                d.IntVlrFondoSolidaridad,
                d.IntWapFormato,
                d.KardexDef,
                Logo = (d.Logo != null) ? Convert.ToBase64String(d.Logo) : "",
                d.Logo1,
                d.LogoEnInformes,
                d.LogoSmart,
                d.PhFacturaxInmueble,
                d.StrActividad,
                d.StrArp,
                d.StrBDRemota,
                d.StrBoton,
                d.StrCargoCartera,
                d.StrCHorasED,
                d.StrCHorasEFD,
                d.StrCHorasEFN,
                d.StrCHorasEN,
                d.StrCHorasFD,
                d.StrCHorasFN,
                d.StrCHorasOd,
                d.StrCHorasON,
                d.StrCiudad,
                d.StrCodDatacredito,
                d.StrCodEntCifin,
                d.StrCodProcredito,
                d.StrConceptoAT,
                d.StrConceptoAUS,
                d.StrConceptoBasico,
                d.StrConceptoBasicoTurno,
                d.StrConceptoCesantias,
                d.StrConceptoComision,
                d.StrConceptoEG,
                d.StrConceptoEGFinal,
                d.StrConceptoIndemnizacion,
                d.StrConceptoIntCesantias,
                d.StrConceptoLM,
                d.StrConceptoLNR,
                d.StrConceptoPrima,
                d.StrConceptoPriVac,
                d.StrConceptoVacaAnticipada,
                d.StrConceptoVacaciones,
                d.StrConceptoVacacionesAnt,
                d.StrConceptoVacacionesCom,
                d.StrConceptoVacacionesDef,
                d.StrConceptoApoyoSostenimiento,
                d.StrContador,
                d.StrCrmParametro1,
                d.StrCrmParametro2,
                d.StrCrmParametro3,
                d.StrCrmParametro4,
                d.StrCuentaInventario,
                d.StrDesAutoRetencion,
                d.StrDescripcionOtros,
                d.StrDescSerie,
                d.StrDescSerie1,
                d.StrDescSerie2,
                d.StrDescSerie3,
                d.StrDesFecha1,
                d.StrDesFecha2,
                d.StrDesFecha3,
                d.StrDesFecha4,
                d.StrDetCarteraCtaDeterioro,
                d.StrDetCarteraCtaGasto,
                d.StrDireccion,
                d.StrDocParametro1,
                d.StrDV,
                d.StrEan,
                d.StrEmpleadoParametro1,
                d.StrEmpresa,
                d.StrF8Dato1,
                d.StrF8Dato2,
                d.StrFax,
                d.StrFormatoCantidad,
                d.StrFormatoCantidadN,
                d.StrFormatoFecha,
                d.StrFormatoICantidad,
                d.StrFormatoIPrecio,
                d.StrFormatoIValor,
                d.StrFormatoPorcentaje,
                d.StrFormatoPrecio,
                d.StrFormatoValor,
                d.StrFormatoValorContable,
                d.StrFormatoValorD,
                d.StrFormatoValorN,
                d.StrFuenteDocNom,
                d.StrFuenteDocTam,
                d.StrFuenteNombre,
                d.StrFuenteNombrePOS,
                d.StrFuenteTamano,
                d.StrFuenteTamanoPOS,
                d.StrInicioUsuarioExterno,
                d.StrInicioUsuarioInterno,
                d.StrInvDesColor,
                d.StrInvDesTalla,
                d.StrIvaGeneral,
                d.StrLinUtilidad,
                d.StrLogo,
                d.StrMail,
                d.StrNit,
                d.StrNombreActParametro1,
                d.StrNombreComercial,
                d.StrNombreContactoTecnico1,
                d.StrNombreContactoTecnico2,
                d.StrNombreContactoTecnico3,
                d.StrNombreContactoTecnico4,
                d.StrNombreContactoTecnico5,
                d.StrNombreLote,
                d.StrNovedadProducto,
                d.StrObsListaPrecios,
                d.StrParam1Producto,
                d.StrParam2Producto,
                d.StrParam3Producto,
                d.StrParam4Producto,
                d.StrParam5Producto,
                d.StrParam6Producto,
                d.StrParam7Producto,
                d.StrParam8Producto,
                d.StrParam9Producto,
                d.StrPBalanzaComLector,
                d.StrPBalanzaComPesa,
                d.StrPlantilla,
                d.StrProductoParametro1,
                d.StrProductoParametro2,
                d.StrProductoParametro3,
                d.StrProductoParametro4,
                d.StrProductoParametro5,
                d.StrProductoParametro6,
                d.StrPwdRemoto,
                d.StrReferenciaIntereses,
                d.StrRepLegal,
                d.strResolContri,
                d.StrRevisorFiscal,
                d.StrRutaCDR,
                d.StrRutaCopias,
                d.StrRutaDocumentos,
                d.StrRutaImagenes,
                d.StrRutaManual,
                d.StrRutaOtros,
                d.StrRutaTempo,
                d.StrRutaTerminos,
                d.StrSerialCloudServices,
                d.StrSerialFacturaE,
                d.StrServidorRemoto,
                d.StrTelefono,
                d.StrTerceroDato0,
                d.StrTerceroDato1,
                d.StrTerceroDato2,
                d.StrTerceroDato3,
                d.StrTerceroDato4,
                d.StrTerceroDato5,
                d.StrTerceroDato6,
                d.StrTerceroDato7,
                d.StrTerceroDatoN1,
                d.StrTerceroDatoN2,
                d.StrTerceroDian,
                d.StrTerceroParametro1,
                d.StrTerceroParametro2,
                d.StrTerceroParametro3,
                d.StrTerceroParametro4,
                d.StrTerceroParametro5,
                d.StrTextoEstadoCuenta1,
                d.StrTextoEstadoCuenta2,
                d.StrTextoLiquidacion,
                d.StrTextoVacaciones,
                d.StrTipoCuenta,
                d.StrTipoEntCifin,
                d.StrTipoId,
                d.StrTitulo1,
                d.StrUsrRemoto,
                d.StrValidaSerie,
                d.StrValidaSerie1,
                d.StrValidaSerie2,
                d.StrValidaSerie3,
                d.StrWeb,
                d.TblTiposDef,
                d.TblVendedoresDef,
                d.TblCiudadesDef,
                d.TblSectoresDef,
                d.TblBarriosDef,
                d.TblEntidadesDef,
                d.TblSucursalesDef,
                d.StrTerTipoIdDef,
                d.StrTerTelefonoDef,
                d.TblCCostoDef,
                d.TblSubCCostoDef,
                d.TblLineasDef,
                d.TblGruposDef,
                d.TblUnidadesDef,
                d.TblIvasDef,
                d.StrTerDireccionDef,
                d.StrTerCodPostalDef,
                d.StrTerMailDef,
                d.IntTerDireccionDef,
                d.IntTerTelefonoDef,
                d.IntTerCodPostalDef,
                d.IntTerMailDef,
                d.TblEmpresasCamposFormato.StrCampo1,
                d.TblEmpresasCamposFormato.StrCampo2,
                d.IntCreaMaestroPV,
                d.IntTempxUsuario,
                d.BitAutoGuardarPos,
                d.StrPOSParametro1,
                d.StrPOSParametro2,
                d.IntF4ListasDePrecio,
                d.StrF4Dato1,
                d.StrF4Dato2,
                d.IntF4TodasListas,
                d.IntF6ProdutosSinSaldo,
                d.TblFormasDePAgoDef,
                d.TblActividadDef,
                d.TblCausasDef,
                d.TblDiagnosticosDef,
                d.TblTiposEventoDef,
                d.TblNivelEventoDef,
                d.TblEstadosDef,
                d.TblReferenciasDef,
                d.TblEstadosCierre,
                d.TblTiposTerceroDef,
                d.TblTercerosDef
            };
            return resultado;
        }
    }
}
