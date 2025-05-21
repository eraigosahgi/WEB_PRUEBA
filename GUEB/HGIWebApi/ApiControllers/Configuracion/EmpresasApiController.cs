using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class EmpresasApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Empresas;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Empresas, CodigosPermisosWS.Contable_Empresas, CodigosPermisosWS.Nomina_Empresas };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConEmpresas;//Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomEmpresas;// Permiso Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosEmpresas;//Permiso POS
                    break;
                case 27:
                    CodigoOpcion = CodigosPermisos.CrmEmpresas;//Permiso CRM
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsEmpresas;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Empresas; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Empresas/Insertar")]
        public HttpResponseMessage Insertar(TblEmpresas TblEmpresa)
        {

            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string url_plataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = auth.App_Codigo.ToString();
                objeto_peticion.IdentificacionEmpresa = auth.Empresa_Identificacion;
                objeto_peticion.EdicionAplicativo = auth.App_Edicion_Codigo; //0;

                ValidarLicencia datos_licencia = new ValidarLicencia();
                datos_licencia.CodigoAplicativo = auth.App_Codigo.ToString();
                datos_licencia.CodigoCompania = auth.App_Parametros.UsuarioCodigoEmpresa.ToString();// "1";
                datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                datos_licencia.IdentificacionEmpresa = auth.Empresa_Identificacion;

                RespuestaLicenciamiento respuesta_licencia = null;

                try
                {
                    Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
                    respuesta_licencia = ctl_licencia.ValidarLicencia(objeto_peticion, datos_licencia, url_plataforma);
                }
                catch (Exception e)
                {
                    string mensaje_adicional = string.Format("Error al obtener la licencia de la empresa con identificación '{0}' en '{1}'.", auth.Empresa_Identificacion, url_plataforma);
                    throw new ApplicationException(string.Format("", e.Message, mensaje_adicional), e.InnerException);
                }

                if (respuesta_licencia == null)
                    throw new ApplicationException(string.Format("Error al obtener la licencia de la empresa con identificación '{0}' en '{1}'.", auth.Empresa_Identificacion, url_plataforma));

                if (respuesta_licencia.DatosAdicionales == null)
                    throw new ApplicationException(string.Format("Error al obtener los datos adicionales de la licencia de la empresa con identificación '{0}' en '{1}'.", auth.Empresa_Identificacion, url_plataforma));

                //Guardamos registro
                TblEmpresas empresa = _empresa.Insertar(TblEmpresa, respuesta_licencia.DatosAdicionales.NumeroEmpresasApp);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,

                    Datos = new
                    {
                        empresa.IntApl1,
                        empresa.IntApl2,
                        empresa.IntApl3,
                        empresa.IntApl4,
                        empresa.IntAutoRetenedor,
                        empresa.IntIdEmpresa,
                        empresa.IntGranContribuyente,
                        empresa.IntRegimen,
                        empresa.IntResp05,
                        empresa.IntResp07,
                        empresa.IntResp09,
                        empresa.IntResp35,
                        empresa.IntTipoPersona,
                        empresa.StrActividad,
                        empresa.StrCiudad,
                        empresa.StrDireccion,
                        empresa.StrDV,
                        empresa.StrEan,
                        empresa.StrEmpresa,
                        empresa.StrFax,
                        empresa.StrMail,
                        empresa.StrNit,
                        empresa.StrSerialCloudServices,
                        empresa.StrSerialFacturaE,
                        empresa.StrTelefono,
                        empresa.StrTipoId,
                        empresa.StrWeb,
                        empresa.IdSeguridad,
                        empresa.strResolContri,
                        Logo = (empresa.Logo != null) ? Convert.ToBase64String(empresa.Logo) : ""
                    }
                };

                //Respuesta correcta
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
        [Route("api/Empresas/Actualizar")]
        public HttpResponseMessage Actualizar(TblEmpresas TblEmpresa)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Actualizar(TblEmpresa);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        empresa.IntApl1,
                        empresa.IntApl2,
                        empresa.IntApl3,
                        empresa.IntApl4,
                        empresa.IntAutoRetenedor,
                        empresa.IntIdEmpresa,
                        empresa.IntGranContribuyente,
                        empresa.IntRegimen,
                        empresa.IntResp05,
                        empresa.IntResp07,
                        empresa.IntResp09,
                        empresa.IntResp35,
                        empresa.IntTipoPersona,
                        empresa.StrActividad,
                        empresa.StrCiudad,
                        empresa.StrDireccion,
                        empresa.StrDV,
                        empresa.StrEan,
                        empresa.StrEmpresa,
                        empresa.StrFax,
                        empresa.StrMail,
                        empresa.StrNit,
                        empresa.StrSerialCloudServices,
                        empresa.StrSerialFacturaE,
                        empresa.StrTelefono,
                        empresa.StrTipoId,
                        empresa.StrWeb,
                        empresa.strResolContri,
                        empresa.IdSeguridad,
                        Logo = (empresa.Logo != null) ? Convert.ToBase64String(empresa.Logo) : ""
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/Empresas/EliminarLogo")]
        public HttpResponseMessage EliminarLogo(int id_empresa)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                _empresa.ActualizarLogo(id_empresa, null);

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Empresas/SubirLogo")]
        public HttpResponseMessage SubirLogo(int id_empresa)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                if (id_empresa == 0)
                {
                    throw new ApplicationException("Debe seleccionar el logo");
                }

                byte[] bytes = null;

                var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

                if (file != null && file.ContentLength > 0)
                {
                    HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                    using (var stream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(stream);
                        bytes = stream.ToArray();
                    }

                    TblEmpresas empresa = _empresa.ActualizarLogo(id_empresa, bytes);

                }
                else
                {
                    throw new ApplicationException("Debe seleccionar el logo");
                }

                string Resultado = Convert.ToBase64String(bytes);


                return Request.CreateResponse(HttpStatusCode.OK, Resultado);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }



        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Empresas/Eliminar")]
        public HttpResponseMessage Eliminar(int codigo_empresa)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(codigo_empresa);

                empresa = _empresa.Eliminar(empresa);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        empresa.IntApl1,
                        empresa.IntApl2,
                        empresa.IntApl3,
                        empresa.IntApl4,
                        empresa.IntAutoRetenedor,
                        empresa.IntIdEmpresa,
                        empresa.IntGranContribuyente,
                        Regimen = empresa.IntRegimen.ToString(),
                        empresa.IntResp05,
                        empresa.IntResp07,
                        empresa.IntResp09,
                        empresa.IntResp35,
                        TipoPersona = empresa.IntTipoPersona.ToString(),
                        empresa.StrActividad,
                        empresa.StrCiudad,
                        empresa.StrDireccion,
                        empresa.StrDV,
                        empresa.StrEan,
                        empresa.StrEmpresa,
                        empresa.StrFax,
                        empresa.StrMail,
                        empresa.StrNit,
                        empresa.StrSerialCloudServices,
                        empresa.StrSerialFacturaE,
                        empresa.StrTelefono,
                        TipoId = empresa.StrTipoId.ToString(),
                        empresa.StrWeb,
                        empresa.IdSeguridad,
                        empresa.strResolContri,
                    }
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

        #region Consultar
        // GET: api/EmpresasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                List<TblEmpresas> empresas = _empresa.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = empresas.Select(d => new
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
                            d.IntImportarInterfaz,
                            d.IntImpresionPos,
                            d.IntImprimeComisionCero,
                            d.IntIncentivoModo,
                            d.IntIncentivoPorDia,
                            d.IntIncentivoPorFestivo,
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
                            d.IntPhTerceroAux,
                            d.IntPhTiempoAsamblea,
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
                            d.StrContador,
                            d.StrCrmParametro1,
                            d.StrCrmParametro2,
                            d.StrCrmParametro3,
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
                            //d.TblEmpresasCamposFormato.StrCampo1,
                            //d.TblEmpresasCamposFormato.StrCampo2,
                            d.IdSeguridad,
                            d.StrTransaccionDocEcommerce,
                            d.StrTerceroDocEcommerce,
                            d.StrBodegaDocEcommerce,
                            d.StrVendedorDocEcommerce,
                        })
                    };

                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = empresas.Select(d => new
                    {
                        Codigo = d.IntIdEmpresa.ToString(),
                        Descripcion = d.StrEmpresa.ToString(),
                    });
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        // GET: api/EmpresasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_empresa, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(codigo_empresa);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        empresa.IntApl1,
                        empresa.IntApl2,
                        empresa.IntApl3,
                        empresa.IntApl4,
                        empresa.IntAutoRetenedor,
                        empresa.IntIdEmpresa,
                        empresa.IntGranContribuyente,
                        empresa.IntRegimen,
                        empresa.IntResp05,
                        empresa.IntResp07,
                        empresa.IntResp09,
                        empresa.IntResp35,
                        empresa.IntTipoPersona,
                        empresa.StrActividad,
                        empresa.StrCiudad,
                        empresa.StrDireccion,
                        empresa.StrDV,
                        empresa.StrEan,
                        empresa.StrEmpresa,
                        empresa.StrFax,
                        empresa.StrMail,
                        empresa.StrNit,
                        empresa.StrSerialCloudServices,
                        empresa.StrSerialFacturaE,
                        empresa.StrTelefono,
                        empresa.StrTipoId,
                        empresa.StrWeb,
                        empresa.IdSeguridad,
                        empresa.strResolContri,
                        Logo = (empresa.Logo != null) ? Convert.ToBase64String(empresa.Logo) : "",
                        empresa.IntPlantillaEcomerce,
                        empresa.StrProductoParametro1
                    }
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/ConsultarAutenticadaSinPermiso")]
        public HttpResponseMessage ConsultarPorCodigoSinPermiso()
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                TblTransacciones trx_ecommerce = null;

                if (!string.IsNullOrWhiteSpace(empresa.StrTransaccionDocEcommerce))
                {
                    Ctrl_Transacciones ctrl_transacciones = new Ctrl_Transacciones(auth);
                    trx_ecommerce = ctrl_transacciones.Consultar(empresa.StrTransaccionDocEcommerce);
                }

                var resultado = new
                {
                    empresa.IntApl1,
                    empresa.IntApl2,
                    empresa.IntApl3,
                    empresa.IntApl4,
                    empresa.IntAutoRetenedor,
                    empresa.IntIdEmpresa,
                    empresa.IntGranContribuyente,
                    empresa.IntRegimen,
                    empresa.IntResp05,
                    empresa.IntResp07,
                    empresa.IntResp09,
                    empresa.IntResp35,
                    empresa.IntTipoPersona,
                    empresa.StrActividad,
                    empresa.StrCiudad,
                    empresa.StrDireccion,
                    empresa.StrDV,
                    empresa.StrEan,
                    empresa.StrEmpresa,
                    empresa.StrFax,
                    empresa.StrMail,
                    empresa.StrNit,
                    empresa.StrSerialCloudServices,
                    empresa.StrSerialFacturaE,
                    empresa.StrTelefono,
                    empresa.StrTipoId,
                    empresa.StrWeb,
                    empresa.IdSeguridad,
                    empresa.strResolContri,
                    Logo = (empresa.Logo != null) ? Convert.ToBase64String(empresa.Logo) : "",
                    empresa.IntPlantillaEcomerce,
                    empresa.StrProductoParametro1,
                    empresa.StrParam1Producto,
                    empresa.StrParam2Producto,
                    empresa.StrParam3Producto,
                    empresa.StrWhatsapp,
                    empresa.StrTextowhatsapp,

                    empresa.StrFacebook,
                    empresa.StrYouTube,
                    empresa.StrTwitter,
                    empresa.StrInstagram,
                    empresa.StrLinkedIn,

                    empresa.StrAvisoPrivacidadEcommerce,
                    empresa.StrTerminosEcommerce,
                    empresa.StrGuiaUsoEcomerce,

                    IntEnvioGratis = (trx_ecommerce != null) ? trx_ecommerce.IntEnvioGratis : false,
                    IntManejaEnvio = (trx_ecommerce != null) ? trx_ecommerce.IntManejaEnvio : false,
                    IntPagoContraEntrega = (trx_ecommerce != null) ? trx_ecommerce.IntPagoContraEntrega : false,
                    IntRecoleccionTienda = (trx_ecommerce != null) ? trx_ecommerce.IntRecoleccionTienda : false,
                    IntPaqueteTienda = (trx_ecommerce != null) ? trx_ecommerce.IntPaqueteTienda : false,

                    empresa.IntInventarioLote,
                    empresa.StrNombreLote,

                    empresa.IntInvTalla,
                    empresa.StrInvDesTalla,

                    empresa.IntInvColor,
                    empresa.StrInvDesColor,

                    empresa.IntMostrarColor,
                    empresa.StrUrlEcomerce,
                    empresa.IntConcatenaLinea,
                    empresa.IntConcatenaGrupo,

                    empresa.StrTransaccionDocEcommerce,
                    empresa.StrTerceroDocEcommerce,
                    empresa.StrBodegaDocEcommerce,
                    empresa.StrVendedorDocEcommerce,

                    // Etiqueta fechas caso
                    empresa.StrDesFecha1,
                    empresa.StrDesFecha2,
                    empresa.StrDesFecha3,
                    empresa.StrDesFecha4,
                    empresa.IntCalculaCartera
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/ConsultarImagen")]
        public HttpResponseMessage ConsultarImagen(int id_empresa)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);

                TblEmpresas empresa = _empresa.Consultar(id_empresa);

                var resultado = new
                {
                    Logo = (empresa.Logo != null) ? Convert.ToBase64String(empresa.Logo) : ""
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

        /// <summary>
        /// Método para obtener la lista de Ciudades con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Empresas _objeto = new Ctrl_Empresas(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Ciudades sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empresas/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Empresas _objeto = new Ctrl_Empresas(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Servicios 

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Empresas/Obtener")]
        public HttpResponseMessage Obtener(string codigo_empresa)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_empresa))
                    throw new Exception("El Código de la Referencia es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);
                List<TblEmpresas> datos = ctrl_Empresas.ConsultarLista(codigo_empresa);

                Empresa enterprise = new Empresa();
                List<HGIData.HGIServiciosWeb.Empresa> resultado = (from item in datos select enterprise.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion
    }
}
