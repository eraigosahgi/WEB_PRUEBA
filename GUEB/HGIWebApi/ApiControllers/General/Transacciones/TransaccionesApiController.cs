using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIFe;
using HGInetFeAPI.ServicioResolucion;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    public class TransaccionesApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Transacciones;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Transacciones };

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTransacciones;//Permiso POS
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsTransacciones;//Permiso WMS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Transacciones; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        /// <summary>
        /// Metodos para obtener permisos del usuario autenticado
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ObtenerPermisos")]
        public HttpResponseMessage ObtenerPermisos()
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Permisos ctrl = new Ctrl_Permisos(auth);

                var resultado = ctrl.ConsultarPorUsuario(auth.App_Usuario, CodigoOpcion, auth.Periodo_de_gracia);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ObtenerPermiso")]
        public HttpResponseMessage ObtenerPermiso(string permiso)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Permisos ctrl = new Ctrl_Permisos(auth);

                var resultado = ctrl.ConsultarPorUsuario(auth.App_Usuario, permiso);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/TransaccionesApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.Consultar();

                Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
                TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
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
                        Datos = transacciones.Select(transaccion => new
                        {
                            //GENERAL
                            transaccion.IntEmpresa,
                            transaccion.IntIdTransaccion,
                            transaccion.StrDescripcion,
                            transaccion.IntCausacion,
                            transaccion.IntPuntoVenta,
                            transaccion.IntPagoF3,
                            transaccion.IntCuadre,
                            transaccion.IntOperacionDoc,
                            transaccion.IntTipoDocumentoElectronico,
                            transaccion.IntEstado,
                            transaccion.IntFormatoFactura,
                            transaccion.IntFormatoPlataformaFE,
                            transaccion.IntManConsecutivo,
                            transaccion.IntContFecha,
                            transaccion.IntBloqueoFecha,
                            transaccion.IntControlPeriodo,
                            transaccion.IntValidaDocRef,
                            transaccion.IntControlFechaLote,
                            transaccion.IntCreaEncabezadoDoc,
                            transaccion.IntOpcionImpresion,
                            transaccion.IntControlCambios,
                            transaccion.IntVisible,
                            transaccion.IntImprimeCant0,
                            transaccion.IntEmailAuto,
                            transaccion.IntImpresionLote,
                            transaccion.IntValidaEstado,
                            transaccion.IntPrecioUnitario,
                            transaccion.IntOrigenPrecioUnitario,
                            transaccion.IntResumen,
                            transaccion.IntPermitePedidoCero,
                            transaccion.IntNoPermite0,
                            fecha_inicial_periodo = calendario.DatFechaInicial,
                            fecha_final_periodo = calendario.DatFechaFinal,
                            transaccion.IntControlUVT,

                            //DOCUMENTOS
                            transaccion.IntManSucursal,
                            transaccion.IntManCCosto,
                            transaccion.IntManSubCCosto,
                            transaccion.IntManClase,
                            transaccion.IntVendedor,
                            transaccion.IntVendedorUsuario,
                            transaccion.IntVinculado,
                            transaccion.IntImagenes,
                            transaccion.IntCasos,
                            transaccion.IntEditAlertaCasos,
                            transaccion.IntLocalEnc,
                            transaccion.IntManReferencia,
                            transaccion.IntDctoRef,
                            transaccion.IntManMoneda,
                            transaccion.IntParametro1,
                            transaccion.IntPagos,
                            transaccion.IntForPagoDIAN,
                            transaccion.IntConceptoDocAdicional,
                            transaccion.IntBodega,
                            transaccion.IntBodegaDestino,
                            transaccion.IntTipoEvento,
                            transaccion.IntSucursalDet,
                            transaccion.IntCCostoDet,
                            transaccion.IntSubCCostoDet,
                            transaccion.IntVendedorDet,
                            transaccion.IntTerceroDet,
                            transaccion.IntVinculadoDet,
                            transaccion.IntMuestraExistencias,
                            transaccion.IntBodegaDet,
                            transaccion.IntIncrementaSerie,
                            transaccion.IntManSerie,
                            transaccion.IntManSerie1,
                            transaccion.IntManSerie2,
                            transaccion.IntManSerie3,
                            transaccion.IntManDocRefD,
                            transaccion.IntActualizaIvaIncluido,
                            transaccion.IntBasesTerceroReferencia,
                            transaccion.IntIvaMonofasico,
                            transaccion.IntFormatoFecha,
                            transaccion.IntObservacionTercero,
                            transaccion.IntIvaIncluido,
                            transaccion.IntManImpuesto1,
                            transaccion.IntManImpuesto2,
                            transaccion.IntIva,
                            transaccion.IntFactura,
                            transaccion.IntDecimalesDet,
                            transaccion.IntDecimalesCartera,
                            transaccion.IntDecimalesTotales,
                            transaccion.IntPlazoDoc,
                            transaccion.IntUtilidad,
                            transaccion.IntActualizaConsecutivo,
                            transaccion.StrObservaciones,
                            transaccion.IntDescuento,
                            transaccion.IntCapPorDescuento,
                            transaccion.IntCapturaDescuento,
                            transaccion.IntOpControlReferencia,
                            transaccion.IntGratis,
                            transaccion.IntCampoProdDet,
                            transaccion.IntVlrBaseImpto,
                            transaccion.IntTalla,
                            transaccion.IntColor,
                            transaccion.IntLote,
                            transaccion.IntLotexVencimiento,
                            transaccion.StrValParametro1,
                            transaccion.StrValParametro2,
                            transaccion.StrValParametro3,
                            transaccion.StrValParametro4,
                            transaccion.IntEditableValor1,
                            transaccion.IntEditableValor2,
                            transaccion.IntEditableValor3,
                            transaccion.IntEditableValor4,
                            transaccion.IntSumValaTotal,
                            transaccion.IntAfectaCosto,
                            transaccion.IntManPresupuesto,
                            transaccion.IntImpPlastico,
                            transaccion.IntFecha1,
                            transaccion.IntFecha2,
                            transaccion.IntActPosVenta,
                            transaccion.IntVendedorPorCaja,
                            transaccion.IntIngresoTicket,
                            transaccion.IntBusquedaPosTactil,
                            transaccion.IntCargaDescripcion1,
                            transaccion.IntBaseImptoDet,
                            transaccion.IntManUbicacion,
                            transaccion.IntPeso,
                            transaccion.IntActivoFijo,

                            //CARTERA
                            transaccion.IntDefaultCartera,
                            transaccion.IntDescuentoFinProd,
                            transaccion.IntTipoReciboPago,
                            transaccion.IntCxC,
                            transaccion.IntCxP,
                            transaccion.IntCapCartera,
                            transaccion.IntCarteraOtroPeriodo,
                            transaccion.IntSoloNeto,
                            transaccion.IntPermitePago,
                            transaccion.IntCapturaTotal,
                            transaccion.IntTotalesManual,
                            transaccion.IntMuestraCantidad,
                            transaccion.IntCantidadUno,
                            transaccion.IntCantidadMinima,
                            transaccion.IntFletes,
                            transaccion.IntFleteNoBases,
                            transaccion.IntFleteXCiudad,
                            transaccion.IntListaPreciosMinimo,
                            transaccion.IntMoneda,
                            transaccion.IntCargarF8,
                            transaccion.IntAjuste,
                            transaccion.IntDescuentoFin,
                            transaccion.IntDescuentoAplicacion,
                            transaccion.IntDescuentoPrioridad1,
                            transaccion.IntDescuentoPrioridad2,
                            transaccion.IntDescuentoPrioridad3,
                            transaccion.IntManCuotas,
                            transaccion.IntIntervaloCuotas,
                            transaccion.IntCapPorIntereses,
                            transaccion.IntManInteres,
                            transaccion.IntValidaPrecio1,
                            transaccion.IntValidacionPrMin,
                            transaccion.IntValidaPrecioMaximo,
                            transaccion.IntListaPreciosMaximo,
                            transaccion.IntImportar,
                            transaccion.IntCostoAlImportar,
                            transaccion.IntAjusteValor,
                            transaccion.IntPlazoDesFinanciero,
                            transaccion.IntValidaPorDescuento,
                            transaccion.IntDescMaxPrioridad1,
                            transaccion.IntDescMaxPrioridad2,
                            transaccion.IntDescMaxPrioridad3,
                            transaccion.IntDescMaxPrioridad4,
                            transaccion.IntControlDiasCartera,
                            transaccion.IntDiasBloqueoCartera,
                            transaccion.IntDiasXDependencia,

                            //INVENTARIOS
                            transaccion.IntTipoTransaccion,
                            transaccion.IntTipoCosteo,
                            transaccion.IntControlExistencias,
                            transaccion.IntPermiteAjuste,
                            transaccion.IntMensajeMin,
                            transaccion.IntMensajeMAx,
                            transaccion.IntManMenudeo,
                            transaccion.IntValidaCantidad,
                            transaccion.IntUndMedida,
                            transaccion.IntCambiaVrUnitario,
                            transaccion.IntRegrabaDoc,
                            transaccion.IntPromocionxCantidad,
                            transaccion.IntManEnsamble,
                            transaccion.IntMuestraCosto,
                            transaccion.IntCapturaCosto,
                            transaccion.IntIvaenCosto,
                            transaccion.IntImpuesto1Costo,
                            transaccion.IntImpuesto2Costo,
                            transaccion.IntCostoAgregado,
                            transaccion.IntCostoAValidar,
                            transaccion.IntTotalCantidadXFactor,
                            transaccion.IntValidaCantidadFactor,
                            transaccion.IntValidaCosto,
                            transaccion.IntTrEnsamble,
                            transaccion.IntTipoEnsamble,
                            transaccion.IntIncluyeProductoEnsamble,
                            transaccion.IntEnsamblexBodega,
                            transaccion.StrBodegaDDef,
                            transaccion.IntManFactor,
                            transaccion.IntCalculoFactor,
                            transaccion.StrFactorTexto,
                            transaccion.IntNoCantidadFactor,
                            transaccion.IntAsignaFactor,
                            transaccion.IntCantidadxFactor,

                            //PEDIDOS
                            transaccion.IntPedido,
                            transaccion.IntTransaccionPedido,
                            transaccion.IntTipoPedido,
                            transaccion.IntGestionPedidos,
                            transaccion.IntGenDocumento,
                            transaccion.IntBodegaAux,
                            transaccion.IntDocumentoAuxTerceroAux,
                            transaccion.IntGenDocumentoCar,
                            transaccion.IntTransaccionGenDocumento,
                            transaccion.IntPorcentajeGen,
                            transaccion.IntTipoComprobante,
                            transaccion.IntManejaPuntos,
                            transaccion.DatVencePuntos,
                            transaccion.IntAccionGestionPedido,
                            transaccion.StrMonedaDocAux,

                            //PRODUCCION
                            transaccion.IntProductoProduccion,
                            transaccion.IntCantidadProduccion,
                            transaccion.IntBtnTerminar,
                            transaccion.IntCostoXEtapas,
                            transaccion.IntVrUnitarioProduccion,

                            //DIAN
                            transaccion.IntControlRangos,
                            transaccion.IntManejaAnexos,
                            transaccion.IntEmailDependencia,
                            transaccion.IntMandatario,
                            transaccion.IntAgrupaDetalle,
                            transaccion.IntDocRefDian,
                            transaccion.InDespatchReference,
                            transaccion.IntReceiptDocument,
                            transaccion.IntAdditionalReference,
                            transaccion.IntFechaAdditionalReference,
                            transaccion.StrNumResolucion,
                            transaccion.StrPrefijo,
                            transaccion.DatFechaIniResol,
                            transaccion.DatFechaResol,
                            transaccion.DatFechaAprob,
                            transaccion.IntDocI,
                            transaccion.IntDocF,
                            transaccion.StrClaveTecnicaDIAN,
                            transaccion.IntAvisoRango,
                            transaccion.IntAvisoRangoDias,
                            transaccion.StrResolucion,
                            transaccion.IntEstadoFacturaE,
                            transaccion.StrIdSetDian,
                            transaccion.IntOpcionEnvioDianPos,
                            transaccion.IntValorPagoPasarela,
                            transaccion.IntExtensionDIAN,
                            transaccion.IntFormaPagoDian,
                            transaccion.IntAlertaAnexos,
                            transaccion.StrCodPrestadorSalud,

                            //PARAMETROS
                            transaccion.IntManReferencia1,
                            transaccion.StrTextoReferencia1,
                            transaccion.IntManReferencia2,
                            transaccion.StrTextoReferencia2,
                            transaccion.IntManReferencia3,
                            transaccion.StrTextoReferencia3,
                            transaccion.IntReferenciaDatosLote,
                            transaccion.IntValParametro1,
                            transaccion.IntValParametro2,
                            transaccion.IntValParametro3,
                            transaccion.IntValParametro4,
                            transaccion.IntFechas,
                            transaccion.StrFecha1,
                            transaccion.StrFecha2,
                            transaccion.StrFecha3,
                            transaccion.StrFecha4,
                            transaccion.IntAlfaRef1,
                            transaccion.IntAlfaRef2,
                            transaccion.IntAlfaRef3,
                            transaccion.IntMuestraTexto1,
                            transaccion.IntDependenciaTerceroAux,
                            transaccion.IntTerceroRfcia,
                            transaccion.StrTipoTerceroRef,
                            transaccion.StrNombreTerceroRef,
                            transaccion.IntSmartPdfAdjunto,
                            transaccion.IntAplicaValParametro1,
                            transaccion.IntAplicaValParametro2,
                            transaccion.IntAplicaValParametro3,
                            transaccion.IntAplicaValParametro4,
                            transaccion.IntPorValParametro1,
                            transaccion.IntPorValParametro2,
                            transaccion.IntPorValParametro3,
                            transaccion.IntPorValParametro4,
                            transaccion.IntPorOrigen1,
                            transaccion.IntPorMaximo,

                            //PAGOS
                            transaccion.IntTipoPago,
                            transaccion.IntNit,
                            transaccion.IntTercero2Detalle,
                            transaccion.IntCuenta,
                            transaccion.IntBase,
                            transaccion.IntBeneficiario,
                            transaccion.IntDetalle,
                            transaccion.IntMuestraCxcYCxp,
                            transaccion.IntComision,
                            transaccion.IntBloqueaPagoNoTercero,
                            transaccion.IntMonedaPago,
                            transaccion.IntManCartera,
                            //transaccion.IntParametro1,
                            transaccion.IntEdadxFechaPago,
                            transaccion.IntGestionPagos,
                            transaccion.IntAccion,
                            transaccion.IntRevCartera,
                            transaccion.StrConceptoPago,
                            transaccion.StrTipoCarteraDiferencia,
                            transaccion.IntOrigenConceptoPago,
                            transaccion.IntDocRefF9,
                            transaccion.StrPagoAbr,
                            transaccion.IntFormaPagoCap,
                            transaccion.IntTipoReciboAux,

                            //IMPUESTOS
                            TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
                            {
                                //IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
                                regimen.IdSeguridad,
                                regimen.IntEmpresa,
                                regimen.IntTransaccion,
                                regimen.IntTerceroReg,
                                regimen.IntTerceroResp05,
                                regimen.IntTerceroResp07,
                                regimen.IntTerceroResp09,
                                regimen.IntTerceroGranC,
                                regimen.IntTerceroAutoR,
                                regimen.IntIva,
                                IntRetIva = regimen.IntRetIva,//( * 100),
                                regimen.BolRetFuente,
                                regimen.BolRetCree,
                                IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,//( * 100),
                                regimen.IntRetIca,
                                regimen.IntRestaRetFte,
                                regimen.IntRestaRetIva,
                                regimen.IntRestaRetIca,
                                regimen.IntPersonaReg,
                            }),

                            //DEFECTO
                            transaccion.StrTerceroDef,
                            transaccion.StrTerceroAuxDef,
                            transaccion.StrClaseDef,
                            transaccion.StrFPAnticiposDef,
                            transaccion.StrBodegaDef,
                            transaccion.StrSucursalesDef,
                            transaccion.StrCCostoDef,
                            transaccion.StrSubCCostoDef,
                            transaccion.StrTransaccionDef,
                            transaccion.StrFormaDePagoDef,
                            transaccion.StrConceptoDocAdicionalDef,

                            //MOVIL
                            transaccion.StrTextoFormatoMovil,
                            transaccion.IntPosicionTextoFormatoMovil,

                            //
                            transaccion.IntBaseReteFteXTercero,
                            transaccion.IntBaseReteIvaXTercero,
                            transaccion.IntBaseReteCreeAIU,

                            //CAMPOS FORMATO
                            transaccion.StrNombreComercialAdd,
                            transaccion.StrDireccionAdd,
                            transaccion.StrTelefonoAdd,
                            transaccion.StrCorreoAdd,
                            transaccion.StrCiudadAdd,
                            transaccion.StrDetalleAddFE1,
                            transaccion.StrDetalleAddFE2,
                            transaccion.StrDetalleAddFE3,
                            transaccion.StrDetalleAddFE4,
                            transaccion.StrDetalleAddFE5,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = transacciones.Select(d => new
                    {
                        Codigo = d.IntIdTransaccion,
                        Descripcion = d.StrDescripcion,
                        VendedorUsuario = d.IntVendedorUsuario,
                        CorreosCampania = d.StrCampania,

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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarPorTipo")]
        public HttpResponseMessage ConsultarPorTipo(int tipo, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.ConsultarTipo(tipo);


                // Consultar permisos extras
                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(auth);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(auth.App_Usuario, "1", "*");

                var transaccionesOpcionPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPermitidas = transacciones.Where(e => transaccionesOpcionPermitidas.Contains(e.IntIdTransaccion)).ToList();

                object resultado;

                //Resultado de validación sin permisos
                resultado = transaccionesPermitidas.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion,
                    VendedorUsuario = d.IntVendedorUsuario

                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // GET: api/TransaccionesApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarDocumentos")]
        public HttpResponseMessage ConsultarDocumentos()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.ConsultarDocumentos();

                object resultado;
                //Resultado de validación con permisos

                //Resultado de validación sin permisos
                resultado = transacciones.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion
                });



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
        /// Consulta lista de transacciones.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <param name="tipo_pos">Para consultar solo transacciones disponibles para POS (Punto de venta)</param>
        /// <returns>Objeto con lista de transacciones.</returns>
        /// 
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, string tipo = "*", bool valida_permiso = false, bool valida_pv = false)
        {
            try
            {
                // Actualizar permisos según aplicación
                ActualizarPermisoAplicacion();

                // Obtiener datos de autencicación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto de Ctrl_Transacciones
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                // Instanciar variable
                LoadResult resultado = new LoadResult();

                // Consultar transacciones
                resultado = _transaccion.Obtener(loadOptions, tipo, valida_pv);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, string tipo = "*", bool valida_pv = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                var resultado = _transaccion.Obtener(loadOptions, tipo, valida_pv, false);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ObtenerListaPos")]
        public HttpResponseMessage ObtenerListaPos()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                // Instanciar objeto de Ctrl_Transacciones
                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
                var transaccionesPos = _transaccion.ObtenerPos();

                // Consultar permisos extras
                Ctrl_OpcionesExtrasPorUsuario _objeto = new Ctrl_OpcionesExtrasPorUsuario(auth);
                var transaccionesPermisos = _objeto.ConsultarPermisosExtra(auth.App_Usuario, "1", "*");

                var transaccionesPermitidas = transaccionesPermisos.Select(e => e.Opcion);
                var transaccionesPosPermitidas = transaccionesPos.Where(e => transaccionesPermitidas.Contains(e.IntIdTransaccion)).ToList();
                object resultado;

                //Resultado de validación sin permisos
                resultado = transaccionesPosPermitidas.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarPagos")]
        public HttpResponseMessage ConsultarPagos()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.ConsultarPagos();

                object resultado;
                //Resultado de validación con permisos

                //Resultado de validación sin permisos
                resultado = transacciones.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion
                });



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        //Se cambia nombre por autorización de Jeferson, por lo de las listas y lo del nombre consultar new
        /// <summary>
        /// Método para obtener lista de Pagos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarPagosNew")]
        public HttpResponseMessage ConsultarPagosNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                List<TblTransacciones> transacciones = _transaccion.ConsultarPagos();
                var resultado = Obtener(loadOptions, transacciones);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Pagos sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarPagosNew")]
        public HttpResponseMessage ConsultarPagosNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                List<TblTransacciones> transacciones = _transaccion.ConsultarPagos();
                var resultado = Obtener(loadOptions, transacciones);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de transacciones.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="valida_permiso"></param>
        /// <param name="tipo_pos">Para consultar solo transacciones disponibles para POS (Punto de venta)</param>
        /// <returns>Objeto con lista de transacciones.</returns>
        /// 
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                // Actualizar permisos según aplicación
                ActualizarPermisoAplicacion();

                // Obtiener datos de autencicación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto de Ctrl_Transacciones
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                // Instanciar variable
                LoadResult resultado = new LoadResult();

                // Consultar transacciones
                resultado = _transaccion.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                var resultado = _transaccion.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarCausaciones")]
        public HttpResponseMessage ConsultarCausaciones()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.ConsultarCausaciones();

                object resultado;
                //Resultado de validación con permisos

                //Resultado de validación sin permisos
                resultado = transacciones.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion
                });



                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        // GET: api/TransaccionesApi
        //Se crea nuevo metodo para consultar el maestro ya que desde algunos sitios se requieren algunas transacciones y desde otros sitios, se necesitan otras.
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarMestro")]
        public HttpResponseMessage ConsultarMestro()
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                List<TblTransacciones> transacciones = _transaccion.ConsultarMaestro();


                var resultado = transacciones.Select(d => new
                {
                    Codigo = d.IntIdTransaccion,
                    Descripcion = d.StrDescripcion
                });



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
        /// Método para obtener lista de Transacciones filtradas por empresa con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarMestroNew")]
        public HttpResponseMessage ConsultarMestro(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                List<TblTransacciones> transacciones = _transaccion.ConsultarMaestro();
                var resultado = Obtener(loadOptions, transacciones);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Transacciones filtradas por empresa sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarMestroNew")]
        public HttpResponseMessage ConsultarMestro(DataSourceLoadOptions loadOptions)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                List<TblTransacciones> transacciones = _transaccion.ConsultarMaestro();
                var resultado = Obtener(loadOptions, transacciones);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/TransaccionesApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_transaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);
                var resultado = new
                {

                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Edicion = auth.App_Edicion_Codigo,
                    Datos = new
                    {
                        //GENERAL
                        transaccion.IntEmpresa,
                        transaccion.IntIdTransaccion,
                        transaccion.StrDescripcion,
                        transaccion.IntCausacion,
                        transaccion.IntPuntoVenta,
                        transaccion.IntPagoF3,
                        transaccion.IntCuadre,
                        transaccion.IntOperacionDoc,
                        transaccion.IntTipoDocumentoElectronico,
                        transaccion.IntEstado,
                        transaccion.IntFormatoFactura,
                        transaccion.IntFormatoPlataformaFE,
                        transaccion.IntManConsecutivo,
                        transaccion.IntContFecha,
                        transaccion.IntBloqueoFecha,
                        transaccion.IntControlPeriodo,
                        transaccion.IntValidaDocRef,
                        transaccion.IntControlFechaLote,
                        transaccion.IntCreaEncabezadoDoc,
                        transaccion.IntOpcionImpresion,
                        transaccion.IntControlCambios,
                        transaccion.IntVisible,
                        transaccion.IntImprimeCant0,
                        transaccion.IntEmailAuto,
                        transaccion.IntImpresionLote,
                        transaccion.IntResumen,
                        transaccion.IntPermitePedidoCero,
                        transaccion.IntNoPermite0,
                        transaccion.IntValidaEstado,
                        transaccion.IntPrecioUnitario,
                        transaccion.IntOrigenPrecioUnitario,
                        transaccion.IntControlUVT,

                        //DOCUMENTOS
                        transaccion.IntManSucursal,
                        transaccion.IntManCCosto,
                        transaccion.IntManSubCCosto,
                        transaccion.IntManClase,
                        transaccion.IntVendedor,
                        transaccion.IntVendedorUsuario,
                        transaccion.IntVinculado,
                        transaccion.IntImagenes,
                        transaccion.IntCasos,
                        transaccion.IntEditAlertaCasos,
                        transaccion.IntLocalEnc,
                        transaccion.IntManReferencia,
                        transaccion.IntDctoRef,
                        transaccion.IntManMoneda,
                        transaccion.IntParametro1,
                        transaccion.IntPagos,
                        transaccion.IntForPagoDIAN,
                        transaccion.IntConceptoDocAdicional,
                        transaccion.IntBodega,
                        transaccion.IntBodegaDestino,
                        transaccion.IntTipoEvento,
                        transaccion.IntSucursalDet,
                        transaccion.IntCCostoDet,
                        transaccion.IntSubCCostoDet,
                        transaccion.IntVendedorDet,
                        transaccion.IntTerceroDet,
                        transaccion.IntVinculadoDet,
                        transaccion.IntMuestraExistencias,
                        transaccion.IntBodegaDet,
                        transaccion.IntIncrementaSerie,
                        transaccion.IntManSerie,
                        transaccion.IntManSerie1,
                        transaccion.IntManSerie2,
                        transaccion.IntManSerie3,
                        transaccion.IntManDocRefD,
                        transaccion.IntActualizaIvaIncluido,
                        transaccion.IntBasesTerceroReferencia,
                        transaccion.IntIvaMonofasico,
                        transaccion.IntFormatoFecha,
                        transaccion.IntObservacionTercero,
                        transaccion.IntIvaIncluido,
                        transaccion.IntManImpuesto1,
                        transaccion.IntManImpuesto2,
                        transaccion.IntIva,
                        transaccion.IntFactura,
                        transaccion.IntDecimalesDet,
                        transaccion.IntDecimalesCartera,
                        transaccion.IntDecimalesTotales,
                        transaccion.IntPlazoDoc,
                        transaccion.IntUtilidad,
                        transaccion.IntActualizaConsecutivo,
                        transaccion.StrObservaciones,
                        transaccion.IntDescuento,
                        transaccion.IntCapPorDescuento,
                        transaccion.IntCapturaDescuento,
                        transaccion.IntOpControlReferencia,
                        transaccion.IntGratis,
                        transaccion.IntCampoProdDet,
                        transaccion.IntVlrBaseImpto,
                        transaccion.IntTalla,
                        transaccion.IntColor,
                        transaccion.IntLote,
                        transaccion.IntLotexVencimiento,
                        transaccion.StrValParametro1,
                        transaccion.StrValParametro2,
                        transaccion.StrValParametro3,
                        transaccion.StrValParametro4,
                        transaccion.IntEditableValor1,
                        transaccion.IntEditableValor2,
                        transaccion.IntEditableValor3,
                        transaccion.IntEditableValor4,
                        transaccion.IntSumValaTotal,
                        transaccion.IntAfectaCosto,
                        transaccion.IntManPresupuesto,
                        transaccion.IntImpPlastico,
                        transaccion.IntFecha1,
                        transaccion.IntFecha2,
                        transaccion.IntActPosVenta,
                        transaccion.IntVendedorPorCaja,
                        transaccion.IntIngresoTicket,
                        transaccion.IntBusquedaPosTactil,
                        transaccion.IntCargaDescripcion1,
                        transaccion.IntBaseImptoDet,
                        transaccion.IntManUbicacion,
                        transaccion.IntPeso,
                        transaccion.IntActivoFijo,

                        //CARTERA
                        transaccion.IntDefaultCartera,
                        transaccion.IntDescuentoFinProd,
                        transaccion.IntTipoReciboPago,
                        transaccion.IntCxC,
                        transaccion.IntCxP,
                        transaccion.IntCapCartera,
                        transaccion.IntCarteraOtroPeriodo,
                        transaccion.IntSoloNeto,
                        transaccion.IntPermitePago,
                        transaccion.IntCapturaTotal,
                        transaccion.IntTotalesManual,
                        transaccion.IntMuestraCantidad,
                        transaccion.IntCantidadUno,
                        transaccion.IntCantidadMinima,
                        transaccion.IntFletes,
                        transaccion.IntFleteNoBases,
                        transaccion.IntFleteXCiudad,
                        transaccion.IntListaPreciosMinimo,
                        transaccion.IntMoneda,
                        transaccion.IntCargarF8,
                        transaccion.IntAjuste,
                        transaccion.IntDescuentoFin,
                        transaccion.IntDescuentoAplicacion,
                        transaccion.IntDescuentoPrioridad1,
                        transaccion.IntDescuentoPrioridad2,
                        transaccion.IntDescuentoPrioridad3,
                        transaccion.IntManCuotas,
                        transaccion.IntIntervaloCuotas,
                        transaccion.IntCapPorIntereses,
                        transaccion.IntManInteres,
                        transaccion.IntValidaPrecio1,
                        transaccion.IntValidacionPrMin,
                        transaccion.IntValidaPrecioMaximo,
                        transaccion.IntListaPreciosMaximo,
                        transaccion.IntImportar,
                        transaccion.IntCostoAlImportar,
                        transaccion.IntAjusteValor,
                        transaccion.IntPlazoDesFinanciero,
                        transaccion.IntValidaPorDescuento,
                        transaccion.IntDescMaxPrioridad1,
                        transaccion.IntDescMaxPrioridad2,
                        transaccion.IntDescMaxPrioridad3,
                        transaccion.IntDescMaxPrioridad4,
                        transaccion.IntControlDiasCartera,
                        transaccion.IntDiasBloqueoCartera,
                        transaccion.IntDiasXDependencia,

                        //INVENTARIOS
                        transaccion.IntTipoTransaccion,
                        transaccion.IntTipoCosteo,
                        transaccion.IntControlExistencias,
                        transaccion.IntPermiteAjuste,
                        transaccion.IntMensajeMin,
                        transaccion.IntMensajeMAx,
                        transaccion.IntManMenudeo,
                        transaccion.IntValidaCantidad,
                        transaccion.IntUndMedida,
                        transaccion.IntCambiaVrUnitario,
                        transaccion.IntRegrabaDoc,
                        transaccion.IntPromocionxCantidad,
                        transaccion.IntManEnsamble,
                        transaccion.IntMuestraCosto,
                        transaccion.IntCapturaCosto,
                        transaccion.IntIvaenCosto,
                        transaccion.IntImpuesto1Costo,
                        transaccion.IntImpuesto2Costo,
                        transaccion.IntCostoAgregado,
                        transaccion.IntCostoAValidar,
                        transaccion.IntTotalCantidadXFactor,
                        transaccion.IntValidaCantidadFactor,
                        transaccion.IntValidaCosto,
                        transaccion.IntTrEnsamble,
                        transaccion.IntTipoEnsamble,
                        transaccion.IntIncluyeProductoEnsamble,
                        transaccion.IntEnsamblexBodega,
                        transaccion.StrBodegaDDef,
                        transaccion.IntManFactor,
                        transaccion.IntCalculoFactor,
                        transaccion.StrFactorTexto,
                        transaccion.IntNoCantidadFactor,
                        transaccion.IntAsignaFactor,
                        transaccion.IntCantidadxFactor,

                        //PEDIDOS
                        transaccion.IntPedido,
                        transaccion.IntTipoPedido,
                        transaccion.IntGestionPedidos,
                        transaccion.IntGenDocumento,
                        transaccion.IntBodegaAux,
                        transaccion.IntDocumentoAuxTerceroAux,
                        transaccion.IntGenDocumentoCar,
                        transaccion.IntTransaccionGenDocumento,
                        transaccion.IntPorcentajeGen,
                        transaccion.IntTransaccionPedido,
                        transaccion.IntTipoComprobante,
                        transaccion.IntManejaPuntos,
                        transaccion.DatVencePuntos,
                        transaccion.IntAccionGestionPedido,
                        transaccion.StrMonedaDocAux,

                        //PRODUCCION
                        transaccion.IntProductoProduccion,
                        transaccion.IntCantidadProduccion,
                        transaccion.IntBtnTerminar,
                        transaccion.IntCostoXEtapas,
                        transaccion.IntVrUnitarioProduccion,

                        //DIAN
                        transaccion.IntControlRangos,
                        transaccion.IntManejaAnexos,
                        transaccion.IntEmailDependencia,
                        transaccion.IntMandatario,
                        transaccion.IntAgrupaDetalle,
                        transaccion.IntDocRefDian,
                        transaccion.InDespatchReference,
                        transaccion.IntReceiptDocument,
                        transaccion.IntAdditionalReference,
                        transaccion.IntFechaAdditionalReference,
                        transaccion.StrNumResolucion,
                        transaccion.StrPrefijo,
                        transaccion.DatFechaIniResol,
                        transaccion.DatFechaResol,
                        transaccion.DatFechaAprob,
                        transaccion.IntDocI,
                        transaccion.IntDocF,
                        transaccion.StrClaveTecnicaDIAN,
                        transaccion.IntAvisoRango,
                        transaccion.IntAvisoRangoDias,
                        transaccion.StrResolucion,
                        transaccion.IntEstadoFacturaE,
                        transaccion.StrIdSetDian,
                        transaccion.IntOpcionEnvioDianPos,
                        transaccion.IntValorPagoPasarela,
                        transaccion.IntExtensionDIAN,
                        transaccion.IntFormaPagoDian,
                        transaccion.IntAlertaAnexos,
                        transaccion.StrCodPrestadorSalud,
                        //PARAMETROS
                        transaccion.IntManReferencia1,
                        transaccion.StrTextoReferencia1,
                        transaccion.IntManReferencia2,
                        transaccion.StrTextoReferencia2,
                        transaccion.IntManReferencia3,
                        transaccion.StrTextoReferencia3,
                        transaccion.IntReferenciaDatosLote,
                        transaccion.IntValParametro1,
                        transaccion.IntValParametro2,
                        transaccion.IntValParametro3,
                        transaccion.IntValParametro4,
                        transaccion.IntFechas,
                        transaccion.StrFecha1,
                        transaccion.StrFecha2,
                        transaccion.StrFecha3,
                        transaccion.StrFecha4,
                        transaccion.IntAlfaRef1,
                        transaccion.IntAlfaRef2,
                        transaccion.IntAlfaRef3,
                        transaccion.IntMuestraTexto1,
                        transaccion.IntDependenciaTerceroAux,
                        transaccion.IntTerceroRfcia,
                        transaccion.StrTipoTerceroRef,
                        transaccion.StrNombreTerceroRef,
                        transaccion.StrCampania,
                        transaccion.IntSmartPdfAdjunto,
                        transaccion.IntAplicaValParametro1,
                        transaccion.IntAplicaValParametro2,
                        transaccion.IntAplicaValParametro3,
                        transaccion.IntAplicaValParametro4,
                        transaccion.IntPorValParametro1,
                        transaccion.IntPorValParametro2,
                        transaccion.IntPorValParametro3,
                        transaccion.IntPorValParametro4,
                        transaccion.IntPorOrigen1,
                        transaccion.IntPorMaximo,

                        //PAGOS
                        transaccion.IntTipoPago,
                        transaccion.IntNit,
                        transaccion.IntTercero2Detalle,
                        transaccion.IntCuenta,
                        transaccion.IntBase,
                        transaccion.IntBeneficiario,
                        transaccion.IntDetalle,
                        transaccion.IntMuestraCxcYCxp,
                        transaccion.IntComision,
                        transaccion.IntBloqueaPagoNoTercero,
                        transaccion.IntMonedaPago,
                        transaccion.IntManCartera,
                        //transaccion.IntParametro1,
                        transaccion.IntEdadxFechaPago,
                        transaccion.IntGestionPagos,
                        transaccion.IntAccion,
                        transaccion.IntRevCartera,
                        transaccion.IntOrigenConceptoPago,
                        transaccion.IntDocRefF9,
                        transaccion.StrPagoAbr,
                        transaccion.IntFormaPagoCap,
                        transaccion.StrConceptoPago,
                        transaccion.StrTipoCarteraDiferencia,
                        transaccion.IntTipoReciboAux,

                        //IMPUESTOS
                        TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
                        {
                            //IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
                            regimen.IdSeguridad,
                            regimen.IntEmpresa,
                            regimen.IntTransaccion,
                            regimen.IntTerceroReg,
                            regimen.IntTerceroResp05,
                            regimen.IntTerceroResp07,
                            regimen.IntTerceroResp09,
                            regimen.IntTerceroGranC,
                            regimen.IntTerceroAutoR,
                            regimen.IntIva,
                            IntRetIva = regimen.IntRetIva,
                            regimen.BolRetFuente,
                            regimen.BolRetCree,
                            IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
                            regimen.IntRetIca,
                            regimen.IntRestaRetFte,
                            regimen.IntRestaRetIva,
                            regimen.IntRestaRetIca,
                            regimen.IntPersonaReg,
                        }),

                        //DEFECTO
                        transaccion.StrTerceroDef,
                        transaccion.StrTerceroAuxDef,
                        transaccion.StrClaseDef,
                        transaccion.StrFPAnticiposDef,
                        transaccion.StrBodegaDef,
                        transaccion.StrCCostoDef,
                        transaccion.StrSubCCostoDef,
                        transaccion.StrSucursalesDef,
                        transaccion.StrTransaccionDef,
                        transaccion.StrFormaDePagoDef,
                        transaccion.StrConceptoDocAdicionalDef,

                        //MOVIL
                        transaccion.StrTextoFormatoMovil,
                        transaccion.IntPosicionTextoFormatoMovil,

                        //
                        transaccion.IntBaseReteFteXTercero,
                        transaccion.IntBaseReteIvaXTercero,
                        transaccion.IntBaseReteCreeAIU,

                        //CAMPOS FORMATO
                        transaccion.StrNombreComercialAdd,
                        transaccion.StrDireccionAdd,
                        transaccion.StrTelefonoAdd,
                        transaccion.StrCorreoAdd,
                        transaccion.StrCiudadAdd,
                        transaccion.StrDetalleAddFE1,
                        transaccion.StrDetalleAddFE2,
                        transaccion.StrDetalleAddFE3,
                        transaccion.StrDetalleAddFE4,
                        transaccion.StrDetalleAddFE5,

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

        // GET: api/TransaccionesApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Transacciones/ConsultarConfiguracion")]
        public HttpResponseMessage ConsultarConfiguracion(string codigo_transaccion, string usuario_caja_pos = "")
        {
            //Tipo = 1 Documentos
            //Tpo =2 Pagos
            //Tipo=3 Causaciones

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

                if (transaccion == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", codigo_transaccion));
                else if (transaccion.IntEstado != 1)
                    throw new ApplicationException(string.Format("La transacción {0} no se encuentra activa.", codigo_transaccion));


                //Se obtiene el consecutivo de esta transaccion para no tener que consultarlo cuando se va empezar hacer el documento
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                int consecutivo = 0;
                //Indica si es un documento o pago(1 - 2) para el proceso de impresion si es de plataforma de FE o con reportes diseñados
                //Si es documento o causacion, busca el ultimo documento de esa transacción en la tabla de documentos
                if (transaccion.IntCausacion == 1 || transaccion.IntCausacion == 3)
                {
                    consecutivo = _documento.ConsultarDocumentoConsecutivo(codigo_transaccion);
                }

                string mensaje_rangos = string.Empty;
                //Control de Rangos
                if (transaccion.IntControlRangos == 1)
                {

                    if (transaccion.IntControlRangos == 1 && transaccion.IntManConsecutivo == 1)///&& transaccion.IntActualizaConsecutivo == 0
					{
                        if (consecutivo < transaccion.IntDocI || consecutivo > transaccion.IntDocF)
                        {
                            mensaje_rangos += "<p> Documento No esta dentro del Rango Permitido</p> <br>";
                        }
                        long a = transaccion.IntDocF - consecutivo;
                        if (a <= transaccion.IntAvisoRango)
                        {
                            mensaje_rangos += string.Format("<p> Solo le quedan {0} Documentos Disponibles de la Resolución Actual </p> <br>", a);
                        }
                        DateTime fecha_Resolucion = transaccion.DatFechaResol.Value;
                        a = Cl_FuncionesFecha.DiasEntreFechas(DateTime.Now, ref fecha_Resolucion, 0);
                        if (a > 0 && a <= transaccion.IntAvisoRangoDias)
                        {
                            mensaje_rangos += string.Format("<p> Solo le quedan {0} Dias Disponibles de la Resolución Actual</p> <br>", a);
                        }

                        if (a < 0)
                        {
                            mensaje_rangos += string.Format("<p> Resolución Vencida</p> <br>");
                        }
                    }
                }

                //Si es pago, busca el ultimo documento de esa transacción en la tabla de pagos
                Ctrl_DocPagos _controlador_pago = new Ctrl_DocPagos(auth);
                if (transaccion.IntCausacion == 2)
                {

                    consecutivo = _controlador_pago.ConsultarPagoConsecutivo(codigo_transaccion);
                }

                HGICtrlGeneral.Configuracion.Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
                TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
                bool dias_siniva = _calendario.ConsultarDiasSinIvas(Cl_Fecha.GetFecha().Date);

                Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(auth);
                TblEmpresas datos_empresa = controlador_empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

                Ctrl_ParametrosAnyo ctrl_prm_anyo = new Ctrl_ParametrosAnyo(auth);
                TblAnos datos_anyo = ctrl_prm_anyo.Consultar(auth.App_Parametros.UsuarioAnyo);

                if (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.Factura.GetHashCode() && dias_siniva == true)
                {
                    dias_siniva = false;
                }

                //            HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                //obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                string temporal = string.Empty;

                if (transaccion.IntPuntoVenta == 1 && !string.IsNullOrEmpty(usuario_caja_pos))
                {
                    Ctrl_UsuariosTemporales _temp = new Ctrl_UsuariosTemporales(auth);
                    TblUsuariosTemporales temp = _temp.ConsultarXUsuario(usuario_caja_pos);
                    if (temp != null)
                    {
                        temporal = temp.StrTemporal;
                    }
                }

                // Obtener último documento de la transacción
                TblDocumentos ultimoDocumento = _documento.ConsultarPorCodigoDoc(codigo_transaccion, consecutivo);

                var resultado = new
                {
                    /**
                     * Pestaña GENERAL
                     */
                    // Sección Control
                    bloquea_fecha = (transaccion.IntBloqueoFecha == 1) ? true : false,
                    controla_fecha = (transaccion.IntContFecha == 1) ? true : false,
                    fecha_ultimo_documento = (ultimoDocumento != null) ? ultimoDocumento.DatFecha : DateTime.Now,
                    crea_encabezado_doc = transaccion.IntCreaEncabezadoDoc,

                    // Sección Opción de impresión
                    IntOpcionImpresion = transaccion.IntOpcionImpresion,

                    //habilita la opcion en el encabezado para ingresar el codigo de la transaccion a usar - debe ser asi por defecto
                    codigo_transaccion = true,
                    //retorna el ultimo consecutivo de la transaccion selecciona y permite mostrarlo en el formulario
                    ultimo_consecutivo = consecutivo,
                    maneja_consecutivo = (transaccion.IntManConsecutivo == 1) ? true : false,
                    //habilita la opcion en el encabezado para ingresar o consultar el tercero a usar - debe ser asi por defecto
                    codigo_tercero = true,
                    //depende del resultado indica si el DocRef del encabezado esta permitido para ingresar informacion solo numerica
                    documento_referencia = (transaccion.IntDctoRef == 1) ? true : false,

                    //impuestos_incluidos = (transaccion.IntIvaIncluido == 1) ? true : false,

                    //habilita el campo referencia1 en el encabezado y permite el ingreso de información numerica o alfanumerica según el campo IntAlfaRef1
                    encabezado_referencia1_maneja = (transaccion.IntManReferencia1 == 1) ? true : false,
                    //indica si el campo referencia1 permite valores numericos o alfanumericos
                    encabezado_referencia1_alfa = (transaccion.IntAlfaRef1 == 1) ? true : false,
                    //titulo del campo referencia1 en el encabezado
                    encabezado_referencia1_texto = transaccion.StrTextoReferencia1,

                    //habilita los campos de sucursal, centro y sub centro de costo
                    encabezado_maneja_sucursal = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSucursal == 1) ? true : false,
                    encabezado_maneja_ccosto = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManCCosto == 1) ? true : false,
                    encabezado_maneja_Subccosto = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSubCCosto == 1) ? true : false,
                    //Clase
                    encabezado_maneja_clase = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManClase == 1) ? true : false,

                    //Dependencia
                    encabezado_maneja_dependencia = (auth.App_Edicion_Codigo <= 1) ? false : (transaccion.IntVinculado == 1) ? true : false,

                    //habilita el vendedor en el documento
                    encabezado_maneja_Vendedor = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntVendedor == 1) ? true : false,

                    //habilita el vendedor en el documento
                    encabezado_maneja_VendedorUsuario = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntVendedorUsuario == 1) ? true : false,

                    ObservacionTercero = transaccion.IntObservacionTercero,
                    //Si es una Nota habilita el campo para que ingrese la transaccion donde se hizo la Factura.
                    codigo_transaccion_aux = (transaccion.IntRevCartera == 1) && (transaccion.IntTipoDocumentoElectronico > 1 && transaccion.IntTipoDocumentoElectronico < 4 || transaccion.IntTipoDocumentoElectronico == 0 || transaccion.IntTipoDocumentoElectronico == 8 || transaccion.IntTipoDocumentoElectronico == 9 || transaccion.IntTipoDocumentoElectronico == 11 || transaccion.IntTipoDocumentoElectronico == 12) ? true : false,

                    //Habilita Transaccion referencia
                    transaccion_referencia = (transaccion.IntRevCartera == 1) ? true : false,

                    fecha_doc = true,
                    //Permite ingresar la fecha de vencimiento del documento en el encabezado - por defecto siempre debe mostrar la fecha actual
                    fecha_vence = true,
                    //Permite ingresar los dias de plazo y al digitar un valor mayor a cero afecta el valor de la fecha_vence - por defecto debe ser 0
                    plazo_doc = true,
                    //Permite ingresar un porcentaje del descuento en el encabezado que afecta cada linea del detalle - por defecto es 0
                    descuento = (transaccion.IntDescuento == 1) ? true : false,

                    /**
                     * Datos empresa
                     */
                    // habilita Parámetro 1 Doc
                    parametro1 = (transaccion.IntParametro1 == 1) ? true : false,
                    // Label Parámetro
                    StrDocParametro1 = datos_empresa.StrDocParametro1,

                    //Maneja Moneda en el documento
                    maneja_moneda = (transaccion.IntManMoneda == 1) ? true : false,
                    //Permite ingresar en el encabezado el tipo de documento referencia que esta generando, no afecta la funcionalidad del documento - es para FE
                    concepto_adicional = (transaccion.IntConceptoDocAdicional == 1) ? true : false,
                    //Permite habilitar 4 Fechas en el encabezado se usan para FE - por defecto las 4 fechas deben mostrar la fecha actual
                    fechas_adicional = (transaccion.IntFechas == 1 || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode()) ? true : false,
                    //Notas DIAN
                    notas_dian = (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDocumetoSoporte.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebitoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCreditoNoReferenciada.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaPOSelectronico.GetHashCode()) ? true : false,
                    //Habilia las formas de pago
                    formas_pago = (transaccion.IntForPagoDIAN == 1) ? true : false,
                    //Retorna el tipo de documento electronico
                    tipo_documento = transaccion.IntTipoDocumentoElectronico,
                    //habilita la columna en el detalle del Valor unitario para mostrar el precio del producto - Por defecto Lista Precio1
                    det_mostrar_valunit = true,
                    //Permite cambiar el precio del producto en el detalle - Por defecto Lista Precio1
                    det_capturar_valor_unitario = (transaccion.IntPrecioUnitario == 1) || (transaccion.IntPrecioUnitario == 2) ? true : false,
                    //Captura el origen del precio si es producto o lote
                    det_origen_valor_unitario = transaccion.IntOrigenPrecioUnitario,
                    //Permite mostrar el valor descuento generado en el detalle segun el porcentaje ingresado en el encabezado - por defecto 0
                    det_mostrar_valordesc = (transaccion.IntDescuento == 1) ? true : false,
                    //Permite mostrar el porcentaje de descuento en el detalle segun el porcentaje ingresado en el encabezado - por defecto 0
                    det_mostrar_pordesc = (transaccion.IntDescuento == 1) ? true : false,
                    //Permite ingresar un valor de descuento en el detalle que afecta los demas calculos de la linea - por defecto 0
                    det_capturar_valordesc = (transaccion.IntCapturaDescuento == 1) ? true : false,
                    //Permite ingresar un porcentaje de descuento en el detalle que afecta los demas calculos de la linea - por defecto 0
                    det_capturar_pordesc = (transaccion.IntCapPorDescuento == 1) ? true : false,
                    det_valida_descmax = (transaccion.IntValidaPorDescuento == 1) ? true : false,
                    det_mostrar_vrimpuesto1 = (transaccion.IntManImpuesto1 == 1) ? true : false,
                    det_mostrar_vrimpuesto2 = (transaccion.IntManImpuesto2 == 1) ? true : false,
                    det_mostrar_producto_gratis = (transaccion.IntGratis == 1) ? true : false,
                    det_asume_cantidad = (auth.App_Edicion_Codigo >= 1) ? transaccion.IntCantidadUno : 0,  // se agrega nuevo campo para POS
                                                                                                           //det_cantidad_minima = (auth.App_Edicion_Codigo.Equals(1)) ? transaccion.IntCantidadMinima : 0,
                    det_cantidad_minima = (auth.App_Edicion_Codigo >= 1) ? transaccion.IntCantidadMinima : 0,
                    det_valida_cantidad = ((transaccion.IntValidaCantidad == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    //Permite indicar que productos son cubiertos y se habilita siempre y cuando sea el dia que esta en tabla
                    det_producto_cubierto = dias_siniva,
                    //El costo del producto se muestra en Valor unitario solo si tiene la opcion de valor kardex sugerido o fijo y si el producto tiene costo
                    det_costo_precio_unitario = (transaccion.IntPrecioUnitario == 2 || transaccion.IntPrecioUnitario == 4) ? true : false,
                    //Desplegable Precio unitario que indica que precio unitario se llevara al documento: Sin precio, Precio Sugerido, Precio Fijo, Kardex sugerido
                    det_precio_unitario = transaccion.IntPrecioUnitario,

                    det_mostrar_sucursal = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntSucursalDet == 1) ? true : false,
                    det_mostrar_ccosto = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntCCostoDet == 1) ? true : false,
                    det_mostrar_subccosto = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntSubCCostoDet == 1) ? true : false,
                    det_mostrar_impPlastico = (transaccion.IntImpPlastico == 1) ? true : false,
                    det_mostrar_talla = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntTalla == 1) ? true : false,
                    det_mostrar_color = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntColor == 1) ? true : false,
                    det_mostrar_lote = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntLote == 1) ? true : false,
                    maneja_lote_vencimiento = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntLotexVencimiento == 1) ? true : false,
                    det_mostrar_serie = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSerie == 1) ? true : false,
                    det_mostrar_serie1 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSerie1 == 1) ? true : false,
                    det_mostrar_serie2 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSerie2 == 1) ? true : false,
                    det_mostrar_serie3 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManSerie3 == 1) ? true : false,
                    det_mostrar_manejadocref = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntManDocRefD == 1) ? true : false,
                    det_mostrar_intfecha1 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntFecha1 == 1) ? true : false,
                    det_mostrar_intfecha2 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntFecha2 == 1) ? true : false,
                    maneja_incremento_serie = (auth.App_Edicion_Codigo < 1) ? true : (transaccion.IntIncrementaSerie == 1) ? true : false,
                    fecha_inicial_periodo = calendario.DatFechaInicial,
                    fecha_final_periodo = calendario.DatFechaFinal,
                    observaciones = transaccion.StrObservaciones,
                    existencia = ((transaccion.IntMuestraExistencias == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    control_existencias = (auth.App_Edicion_Codigo >= 1) ? transaccion.IntControlExistencias : 0,
                    tipo_movimiento = (auth.App_Edicion_Codigo >= 1) ? transaccion.IntTipoTransaccion : 0,
                    costo = (transaccion.IntMuestraCosto == 1) ? true : false,
                    control_costo = auth.App_Edicion_Codigo >= 1 ? transaccion.IntValidaCosto : 0,
                    det_mostrar_costo = ((transaccion.IntMuestraCosto == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    det_capturar_costo = ((transaccion.IntCapturaCosto == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    cantidad_minima = (auth.App_Edicion_Codigo >= 1) ? transaccion.IntCantidadMinima : 0,
                    valida_precio_minimo = ((transaccion.IntValidaPrecio1 == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    encabezado_maneja_bodega = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntBodega == 1) ? true : false,//Si la edición no es mayor a 0, entonces validamos si esta activa la bodega
                    encabezado_maneja_bodega_d = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntBodegaDestino == 1) ? true : false,//Si la edición no es mayor a 0, entonces validamos si esta activa la bodega
                    encabezado_maneja_pedido = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntPedido == 1) ? true : false,//Si la edición no es mayor a 0, entonces validamos si esta activa el pedido
                    encabezado_pedido_transaccion = transaccion.IntTransaccionPedido,
                    encabezado_captura_cartera = (transaccion.IntCapCartera == 1) ? true : false,
                    encabezado_cartera_predeterminada = (transaccion.IntDefaultCartera == 1) ? true : false,
                    encabezado_cartera_mancuotas = (auth.App_Edicion_Codigo <= 1) ? false : (transaccion.IntManCuotas == 1) ? true : false,
                    encabezado_cartera_intervalocuotas = transaccion.IntIntervaloCuotas,
                    encabezado_cartera_origeninteres = transaccion.IntCapPorIntereses,
                    encabezado_cartera_manintereses = transaccion.IntManInteres,
                    encabezado_totales_manuales = (transaccion.IntTotalesManual == 1) ? true : false,
                    encabezado_carga_documento_F8 = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntCargarF8 == 1) ? true : false,
                    det_mostrar_factor = (auth.App_Edicion_Codigo <= 1) ? false : (transaccion.IntManFactor == 1) ? true : false,
                    det_str_factor = string.IsNullOrEmpty(transaccion.StrFactorTexto) ? "Factor" : transaccion.StrFactorTexto,
                    transaccion_maneja_IntCalculoFactor = (auth.App_Edicion_Codigo <= 1) ? false : (transaccion.IntCalculoFactor == 1) ? true : false,
                    transaccion_maneja_IntCantidadxFactor = (auth.App_Edicion_Codigo <= 1) ? false : (transaccion.IntCantidadxFactor == 1) ? true : false,
                    asigna_factor = (auth.App_Edicion_Codigo <= 1) ? 0 : transaccion.IntAsignaFactor,

                    //Parametros
                    encabezado_maneja_terceroRfcia = (auth.App_Edicion_Codigo < 1) ? false : (transaccion.IntTerceroRfcia == 1) ? true : false,
                    encabezado_nombre_terceroRfcia = transaccion.StrNombreTerceroRef,

                    //Defecto
                    defecto_doc_adicional = transaccion.StrConceptoDocAdicionalDef,
                    defecto_tercero = transaccion.StrTerceroDef,
                    defecto_terceroAux = transaccion.StrTerceroAuxDef,
                    defecto_Clase = transaccion.StrClaseDef,
                    defecto_FPAnticipos = transaccion.StrFPAnticiposDef,
                    defecto_bodega = transaccion.StrBodegaDef,
                    defecto_bodega_d = transaccion.StrBodegaDDef,
                    defecto_centro_costo = transaccion.StrCCostoDef,
                    defecto_sub_centro_costo = transaccion.StrSubCCostoDef,
                    defecto_sucursales = transaccion.StrSucursalesDef,
                    defecto_transaccion = transaccion.StrTransaccionDef,
                    defecto_forma_de_pago = transaccion.StrFormaDePagoDef,
                    defecto_concepto_doc_adicional = transaccion.StrConceptoDocAdicionalDef,
                    //Indica si es un documento o pago(1 - 2) para el proceso de impresion si es de plataforma de FE o con reportes diseñados
                    tipo_transaccion = transaccion.IntCausacion,

                    /////////Pagos
                    pagos_tipo_pago = (transaccion.IntTipoPago == 1) ? true : false,
                    pagos_maneja_tercero = (transaccion.IntNit == 1) ? true : false,
                    pagos_maneja_cuenta = (transaccion.IntCuenta == 1) ? true : false,
                    pagos_maneja_base = (transaccion.IntBase == 1) ? true : false,
                    pagos_maneja_detalle = (transaccion.IntDetalle == 1) ? true : false,
                    modo_contable_usuario = (datos_empresa.IntModoGral == 2) ? auth.App_Parametros.UsuarioModoContable : datos_empresa.IntModoGral,
                    modo_contable_empresa = datos_empresa.IntModoGral,
                    pagos_bloquea_no_tercero = (transaccion.IntBloqueaPagoNoTercero == 1) ? true : false,
                    origen_concepto_pago = transaccion.IntOrigenConceptoPago,

                    //Documento Tipo POS(Punto de Venta)
                    punto_venta = ((transaccion.IntPuntoVenta == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    banco_en_pos = (datos_empresa.IntMostrarBanco == 1) ? true : false,
                    //Permite Ajuste en Inventario(Proceso de toma Fisica)
                    permite_ajuste = ((transaccion.IntPermiteAjuste == 1) && (auth.App_Edicion_Codigo >= 1)) ? true : false,
                    compra_electronica = (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.CompraElectronica.GetHashCode()) ? true : false,
                    concepto_pago = transaccion.StrConceptoPago,
                    naturaleza = _controlador_pago.GetTransaccionNaturaleza(codigo_transaccion, true),//Cl_FuncionesBD.GetTransaccionNaturaleza(codigo_transaccion, true, ref obj_variables_globales),
                    naturaleza_new = _controlador_pago.GetTransaccionNaturaleza(codigo_transaccion, false),//Cl_FuncionesBD.GetTransaccionNaturaleza(codigo_transaccion, false, ref obj_variables_globales),
                                                                                                           // Validar estado Impresión en lote de documentos
                    permite_impresion_lote = (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NoAplica.GetHashCode()) ? (transaccion.IntImpresionLote == 1) ? true : false : false,
                    // Validar si transacción maneja anexos
                    transaccion_maneja_anexo = (transaccion.IntManejaAnexos == 1) ? true : false,
                    transaccion_control_uvt = transaccion.IntControlUVT,
                    valor_uvt = (datos_anyo != null) ? datos_anyo.IntUvt : 0,
                    mensaje_control_rangos = mensaje_rangos,
                    temporal_usuario = temporal,
                    empresa_maneja_temporales = (datos_empresa.IntTempxUsuario) ? true : false,
                    tipo_envio_dian_pos = transaccion.IntOpcionEnvioDianPos,
                    transaccion_maneja_puntos = transaccion.IntManejaPuntos,
                    det_ingreso_ticket = (transaccion.IntIngresoTicket == 1) ? true : false,
                    costeo_registro = (datos_empresa.IntKardexAut == 1) ? true : false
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
        [Route("api/Transacciones/ConsultarDocumentoConsecutivo")]
        public HttpResponseMessage ConsultarDocumentoConsecutivo(string codigo_transaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

                if (transaccion == null)
                    throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", codigo_transaccion));
                else if (transaccion.IntEstado != 1)
                    throw new ApplicationException(string.Format("La transacción {0} no se encuentra activa.", codigo_transaccion));

                //Se obtiene el consecutivo de esta transaccion para no tener que consultarlo cuando se va empezar hacer el documento
                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
                int consecutivo = _documento.ConsultarDocumentoConsecutivo(codigo_transaccion);

                return Request.CreateResponse(HttpStatusCode.OK, consecutivo);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método que permite obtener datos de servicios externos y usarlos en la lista filtrable de DevExpress.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions, List<TblTransacciones> datos)
        {
            try
            {
                LoadResult resultado = new LoadResult();

                try
                {
                    resultado = DataSourceLoader.Load(datos, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
        #endregion

        #region Insertar
        // POST: api/TransaccionesApi
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Transacciones/Insertar")]
        public HttpResponseMessage Insertar(TblTransacciones TblTransaccion)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransaccion.IntIdTransaccion = TblTransaccion.IntIdTransaccion.Trim();

                //Guardamos registro
                TblTransacciones transaccion = _transaccion.Insertar(TblTransaccion);

                object resultado = null;

                //Generamos respuesta de la petición
                if (transaccion != null)
                {
                    resultado = new
                    {

                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = new
                        {
                            //GENERAL
                            transaccion.IntEmpresa,
                            transaccion.IntIdTransaccion,
                            transaccion.StrDescripcion,
                            transaccion.IntCausacion,
                            transaccion.IntPuntoVenta,
                            transaccion.IntPagoF3,
                            transaccion.IntCuadre,
                            transaccion.IntOperacionDoc,
                            transaccion.IntTipoDocumentoElectronico,
                            transaccion.IntEstado,
                            transaccion.IntFormatoFactura,
                            transaccion.IntFormatoPlataformaFE,
                            transaccion.IntManConsecutivo,
                            transaccion.IntContFecha,
                            transaccion.IntBloqueoFecha,
                            transaccion.IntControlPeriodo,
                            transaccion.IntValidaDocRef,
                            transaccion.IntControlFechaLote,
                            transaccion.IntCreaEncabezadoDoc,
                            transaccion.IntOpcionImpresion,
                            transaccion.IntControlCambios,
                            transaccion.IntVisible,
                            transaccion.IntImprimeCant0,
                            transaccion.IntEmailAuto,
                            transaccion.IntImpresionLote,
                            transaccion.IntResumen,
                            transaccion.IntPermitePedidoCero,
                            transaccion.IntNoPermite0,
                            transaccion.IntValidaEstado,
                            transaccion.IntPrecioUnitario,
                            transaccion.IntOrigenPrecioUnitario,

                            //DOCUMENTOS
                            transaccion.IntManSucursal,
                            transaccion.IntManCCosto,
                            transaccion.IntManSubCCosto,
                            transaccion.IntManClase,
                            transaccion.IntVendedor,
                            transaccion.IntVendedorUsuario,
                            transaccion.IntVinculado,
                            transaccion.IntImagenes,
                            transaccion.IntCasos,
                            transaccion.IntEditAlertaCasos,
                            transaccion.IntLocalEnc,
                            transaccion.IntManReferencia,
                            transaccion.IntDctoRef,
                            transaccion.IntManMoneda,
                            transaccion.IntParametro1,
                            transaccion.IntPagos,
                            transaccion.IntForPagoDIAN,
                            transaccion.IntConceptoDocAdicional,
                            transaccion.IntBodega,
                            transaccion.IntBodegaDestino,
                            transaccion.IntTipoEvento,
                            transaccion.IntSucursalDet,
                            transaccion.IntCCostoDet,
                            transaccion.IntSubCCostoDet,
                            transaccion.IntVendedorDet,
                            transaccion.IntTerceroDet,
                            transaccion.IntVinculadoDet,
                            transaccion.IntMuestraExistencias,
                            transaccion.IntBodegaDet,
                            transaccion.IntIncrementaSerie,
                            transaccion.IntManSerie,
                            transaccion.IntManSerie1,
                            transaccion.IntManSerie2,
                            transaccion.IntManSerie3,
                            transaccion.IntManDocRefD,
                            transaccion.IntActualizaIvaIncluido,
                            transaccion.IntBasesTerceroReferencia,
                            transaccion.IntIvaMonofasico,
                            transaccion.IntFormatoFecha,
                            transaccion.IntObservacionTercero,
                            transaccion.IntIvaIncluido,
                            transaccion.IntManImpuesto1,
                            transaccion.IntManImpuesto2,
                            transaccion.IntIva,
                            transaccion.IntFactura,
                            transaccion.IntDecimalesDet,
                            transaccion.IntDecimalesCartera,
                            transaccion.IntDecimalesTotales,
                            transaccion.IntPlazoDoc,
                            transaccion.IntUtilidad,
                            transaccion.IntActualizaConsecutivo,
                            transaccion.StrObservaciones,
                            transaccion.IntDescuento,
                            transaccion.IntCapPorDescuento,
                            transaccion.IntCapturaDescuento,
                            transaccion.IntOpControlReferencia,
                            transaccion.IntGratis,
                            transaccion.IntCampoProdDet,
                            transaccion.IntVlrBaseImpto,
                            transaccion.IntTalla,
                            transaccion.IntColor,
                            transaccion.IntLote,
                            transaccion.IntLotexVencimiento,
                            transaccion.StrValParametro1,
                            transaccion.StrValParametro2,
                            transaccion.StrValParametro3,
                            transaccion.StrValParametro4,
                            transaccion.IntEditableValor1,
                            transaccion.IntEditableValor2,
                            transaccion.IntEditableValor3,
                            transaccion.IntEditableValor4,
                            transaccion.IntSumValaTotal,
                            transaccion.IntAfectaCosto,
                            transaccion.IntManPresupuesto,
                            transaccion.IntImpPlastico,
                            transaccion.IntFecha1,
                            transaccion.IntFecha2,
                            transaccion.IntActPosVenta,
                            transaccion.IntVendedorPorCaja,
                            transaccion.IntIngresoTicket,
                            transaccion.IntBusquedaPosTactil,
                            transaccion.IntCargaDescripcion1,
                            transaccion.IntBaseImptoDet,
                            transaccion.IntManUbicacion,
                            transaccion.IntPeso,
                            transaccion.IntActivoFijo,

                            //CARTERA
                            transaccion.IntDefaultCartera,
                            transaccion.IntDescuentoFinProd,
                            transaccion.IntTipoReciboPago,
                            transaccion.IntCxC,
                            transaccion.IntCxP,
                            transaccion.IntCapCartera,
                            transaccion.IntCarteraOtroPeriodo,
                            transaccion.IntSoloNeto,
                            transaccion.IntPermitePago,
                            transaccion.IntCapturaTotal,
                            transaccion.IntTotalesManual,
                            transaccion.IntMuestraCantidad,
                            transaccion.IntCantidadUno,
                            transaccion.IntCantidadMinima,
                            transaccion.IntFletes,
                            transaccion.IntFleteNoBases,
                            transaccion.IntFleteXCiudad,
                            transaccion.IntListaPreciosMinimo,
                            transaccion.IntMoneda,
                            transaccion.IntCargarF8,
                            transaccion.IntAjuste,
                            transaccion.IntDescuentoFin,
                            transaccion.IntDescuentoAplicacion,
                            transaccion.IntDescuentoPrioridad1,
                            transaccion.IntDescuentoPrioridad2,
                            transaccion.IntDescuentoPrioridad3,
                            transaccion.IntManCuotas,
                            transaccion.IntIntervaloCuotas,
                            transaccion.IntCapPorIntereses,
                            transaccion.IntManInteres,
                            transaccion.IntValidaPrecio1,
                            transaccion.IntValidacionPrMin,
                            transaccion.IntValidaPrecioMaximo,
                            transaccion.IntListaPreciosMaximo,
                            transaccion.IntImportar,
                            transaccion.IntCostoAlImportar,
                            transaccion.IntAjusteValor,
                            transaccion.IntPlazoDesFinanciero,
                            transaccion.IntValidaPorDescuento,
                            transaccion.IntDescMaxPrioridad1,
                            transaccion.IntDescMaxPrioridad2,
                            transaccion.IntDescMaxPrioridad3,
                            transaccion.IntDescMaxPrioridad4,
                            transaccion.IntControlDiasCartera,
                            transaccion.IntDiasBloqueoCartera,
                            transaccion.IntDiasXDependencia,

                            //INVENTARIOS
                            transaccion.IntTipoTransaccion,
                            transaccion.IntTipoCosteo,
                            transaccion.IntControlExistencias,
                            transaccion.IntPermiteAjuste,
                            transaccion.IntMensajeMin,
                            transaccion.IntMensajeMAx,
                            transaccion.IntManMenudeo,
                            transaccion.IntValidaCantidad,
                            transaccion.IntUndMedida,
                            transaccion.IntCambiaVrUnitario,
                            transaccion.IntRegrabaDoc,
                            transaccion.IntPromocionxCantidad,
                            transaccion.IntManEnsamble,
                            transaccion.IntMuestraCosto,
                            transaccion.IntCapturaCosto,
                            transaccion.IntIvaenCosto,
                            transaccion.IntImpuesto1Costo,
                            transaccion.IntImpuesto2Costo,
                            transaccion.IntCostoAgregado,
                            transaccion.IntCostoAValidar,
                            transaccion.IntTotalCantidadXFactor,
                            transaccion.IntValidaCantidadFactor,
                            transaccion.IntValidaCosto,
                            transaccion.IntTrEnsamble,
                            transaccion.IntTipoEnsamble,
                            transaccion.IntIncluyeProductoEnsamble,
                            transaccion.IntEnsamblexBodega,
                            transaccion.StrBodegaDDef,
                            transaccion.IntManFactor,
                            transaccion.IntCalculoFactor,
                            transaccion.StrFactorTexto,
                            transaccion.IntNoCantidadFactor,
                            transaccion.IntAsignaFactor,
                            transaccion.IntCantidadxFactor,

                            //PEDIDOS
                            transaccion.IntPedido,
                            transaccion.IntTipoPedido,
                            transaccion.IntGestionPedidos,
                            transaccion.IntGenDocumento,
                            transaccion.IntBodegaAux,
                            transaccion.IntDocumentoAuxTerceroAux,
                            transaccion.IntGenDocumentoCar,
                            transaccion.IntTransaccionGenDocumento,
                            transaccion.IntPorcentajeGen,
                            transaccion.IntTransaccionPedido,
                            transaccion.IntTipoComprobante,
                            transaccion.IntManejaPuntos,
                            transaccion.DatVencePuntos,
                            transaccion.IntAccionGestionPedido,
                            transaccion.StrMonedaDocAux,

                            //PRODUCCION
                            transaccion.IntProductoProduccion,
                            transaccion.IntCantidadProduccion,
                            transaccion.IntBtnTerminar,
                            transaccion.IntCostoXEtapas,
                            transaccion.IntVrUnitarioProduccion,

                            //DIAN
                            transaccion.IntControlRangos,
                            transaccion.IntManejaAnexos,
                            transaccion.IntEmailDependencia,
                            transaccion.IntMandatario,
                            transaccion.IntAgrupaDetalle,
                            transaccion.IntDocRefDian,
                            transaccion.InDespatchReference,
                            transaccion.IntReceiptDocument,
                            transaccion.IntAdditionalReference,
                            transaccion.IntFechaAdditionalReference,
                            transaccion.StrNumResolucion,
                            transaccion.StrPrefijo,
                            transaccion.DatFechaIniResol,
                            transaccion.DatFechaResol,
                            transaccion.DatFechaAprob,
                            transaccion.IntDocI,
                            transaccion.IntDocF,
                            transaccion.StrClaveTecnicaDIAN,
                            transaccion.IntAvisoRango,
                            transaccion.IntAvisoRangoDias,
                            transaccion.StrResolucion,
                            transaccion.IntEstadoFacturaE,
                            transaccion.StrIdSetDian,
                            transaccion.IntOpcionEnvioDianPos,
                            transaccion.IntValorPagoPasarela,
                            transaccion.IntExtensionDIAN,
                            transaccion.IntFormaPagoDian,
                            transaccion.IntAlertaAnexos,
                            transaccion.StrCodPrestadorSalud,
                            //PARAMETROS
                            transaccion.IntManReferencia1,
                            transaccion.StrTextoReferencia1,
                            transaccion.IntManReferencia2,
                            transaccion.StrTextoReferencia2,
                            transaccion.IntManReferencia3,
                            transaccion.StrTextoReferencia3,
                            transaccion.IntReferenciaDatosLote,
                            transaccion.IntValParametro1,
                            transaccion.IntValParametro2,
                            transaccion.IntValParametro3,
                            transaccion.IntValParametro4,
                            transaccion.IntFechas,
                            transaccion.StrFecha1,
                            transaccion.StrFecha2,
                            transaccion.StrFecha3,
                            transaccion.StrFecha4,
                            transaccion.IntAlfaRef1,
                            transaccion.IntAlfaRef2,
                            transaccion.IntAlfaRef3,
                            transaccion.IntMuestraTexto1,
                            transaccion.IntDependenciaTerceroAux,
                            transaccion.IntTerceroRfcia,
                            transaccion.StrTipoTerceroRef,
                            transaccion.StrNombreTerceroRef,
                            transaccion.StrCampania,
                            transaccion.IntSmartPdfAdjunto,
                            transaccion.IntAplicaValParametro1,
                            transaccion.IntAplicaValParametro2,
                            transaccion.IntAplicaValParametro3,
                            transaccion.IntAplicaValParametro4,
                            transaccion.IntPorValParametro1,
                            transaccion.IntPorValParametro2,
                            transaccion.IntPorValParametro3,
                            transaccion.IntPorValParametro4,
                            transaccion.IntPorOrigen1,
                            transaccion.IntPorMaximo,

                            //PAGOS
                            transaccion.IntTipoPago,
                            transaccion.IntNit,
                            transaccion.IntTercero2Detalle,
                            transaccion.IntCuenta,
                            transaccion.IntBase,
                            transaccion.IntBeneficiario,
                            transaccion.IntDetalle,
                            transaccion.IntMuestraCxcYCxp,
                            transaccion.IntComision,
                            transaccion.IntBloqueaPagoNoTercero,
                            transaccion.IntMonedaPago,
                            transaccion.IntManCartera,
                            //transaccion.IntParametro1,
                            transaccion.IntEdadxFechaPago,
                            transaccion.IntGestionPagos,
                            transaccion.IntAccion,
                            transaccion.IntRevCartera,
                            transaccion.IntOrigenConceptoPago,
                            transaccion.IntDocRefF9,
                            transaccion.StrPagoAbr,
                            transaccion.IntFormaPagoCap,
                            transaccion.StrConceptoPago,
                            transaccion.StrTipoCarteraDiferencia,
                            transaccion.IntTipoReciboAux,

                            //IMPUESTOS
                            TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
                            {
                                //IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
                                regimen.IdSeguridad,
                                regimen.IntEmpresa,
                                regimen.IntTransaccion,
                                regimen.IntTerceroReg,
                                regimen.IntTerceroResp05,
                                regimen.IntTerceroResp07,
                                regimen.IntTerceroResp09,
                                regimen.IntTerceroGranC,
                                regimen.IntTerceroAutoR,
                                regimen.IntIva,
                                IntRetIva = regimen.IntRetIva,
                                regimen.BolRetFuente,
                                regimen.BolRetCree,
                                IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
                                regimen.IntRetIca,
                                regimen.IntRestaRetFte,
                                regimen.IntRestaRetIva,
                                regimen.IntRestaRetIca,
                                regimen.IntPersonaReg,
                            }),

                            //DEFECTO
                            transaccion.StrTerceroDef,
                            transaccion.StrTerceroAuxDef,
                            transaccion.StrClaseDef,
                            transaccion.StrFPAnticiposDef,
                            transaccion.StrBodegaDef,
                            transaccion.StrCCostoDef,
                            transaccion.StrSubCCostoDef,
                            transaccion.StrSucursalesDef,
                            transaccion.StrTransaccionDef,
                            transaccion.StrFormaDePagoDef,
                            transaccion.StrConceptoDocAdicionalDef,

                            //MOVIL
                            transaccion.StrTextoFormatoMovil,
                            transaccion.IntPosicionTextoFormatoMovil,

                            //
                            transaccion.IntBaseReteFteXTercero,
                            transaccion.IntBaseReteIvaXTercero,
                            transaccion.IntBaseReteCreeAIU,

                            //CAMPOS FORMATO
                            transaccion.StrNombreComercialAdd,
                            transaccion.StrDireccionAdd,
                            transaccion.StrTelefonoAdd,
                            transaccion.StrCorreoAdd,
                            transaccion.StrCiudadAdd,
                            transaccion.StrDetalleAddFE1,
                            transaccion.StrDetalleAddFE2,
                            transaccion.StrDetalleAddFE3,
                            transaccion.StrDetalleAddFE4,
                            transaccion.StrDetalleAddFE5,

                        }
                    };
                }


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
        // PUT: api/TransaccionesApi
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Transacciones/Actualizar")]
        public HttpResponseMessage Actualizar(TblTransacciones TblTransaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
                Ctrl_RetRegimen _retregimen = new Ctrl_RetRegimen(auth);

                List<TblRetRegimen> lista_regimen = _retregimen.Actualizar(TblTransaccion.IntIdTransaccion, TblTransaccion.TblRetRegimen.ToList());

                TblTransacciones transaccion = _transaccion.Actualizar(TblTransaccion);

                object resultado = null;

                //Generamos respuesta de la petición
                if (transaccion != null)
                {
                    resultado = new
                    {

                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = new
                        {
                            //GENERAL
                            transaccion.IntEmpresa,
                            transaccion.IntIdTransaccion,
                            transaccion.StrDescripcion,
                            transaccion.IntCausacion,
                            transaccion.IntPuntoVenta,
                            transaccion.IntPagoF3,
                            transaccion.IntCuadre,
                            transaccion.IntOperacionDoc,
                            transaccion.IntTipoDocumentoElectronico,
                            transaccion.IntEstado,
                            transaccion.IntFormatoFactura,
                            transaccion.IntFormatoPlataformaFE,
                            transaccion.IntManConsecutivo,
                            transaccion.IntContFecha,
                            transaccion.IntBloqueoFecha,
                            transaccion.IntControlPeriodo,
                            transaccion.IntValidaDocRef,
                            transaccion.IntControlFechaLote,
                            transaccion.IntCreaEncabezadoDoc,
                            transaccion.IntOpcionImpresion,
                            transaccion.IntControlCambios,
                            transaccion.IntVisible,
                            transaccion.IntImprimeCant0,
                            transaccion.IntEmailAuto,
                            transaccion.IntImpresionLote,
                            transaccion.IntResumen,
                            transaccion.IntPermitePedidoCero,
                            transaccion.IntNoPermite0,
                            transaccion.IntValidaEstado,
                            transaccion.IntPrecioUnitario,
                            transaccion.IntOrigenPrecioUnitario,

                            //DOCUMENTOS
                            transaccion.IntManSucursal,
                            transaccion.IntManCCosto,
                            transaccion.IntManSubCCosto,
                            transaccion.IntManClase,
                            transaccion.IntVendedor,
                            transaccion.IntVendedorUsuario,
                            transaccion.IntVinculado,
                            transaccion.IntImagenes,
                            transaccion.IntCasos,
                            transaccion.IntEditAlertaCasos,
                            transaccion.IntLocalEnc,
                            transaccion.IntManReferencia,
                            transaccion.IntDctoRef,
                            transaccion.IntManMoneda,
                            transaccion.IntParametro1,
                            transaccion.IntPagos,
                            transaccion.IntForPagoDIAN,
                            transaccion.IntConceptoDocAdicional,
                            transaccion.IntBodega,
                            transaccion.IntBodegaDestino,
                            transaccion.IntTipoEvento,
                            transaccion.IntSucursalDet,
                            transaccion.IntCCostoDet,
                            transaccion.IntSubCCostoDet,
                            transaccion.IntVendedorDet,
                            transaccion.IntTerceroDet,
                            transaccion.IntVinculadoDet,
                            transaccion.IntMuestraExistencias,
                            transaccion.IntBodegaDet,
                            transaccion.IntIncrementaSerie,
                            transaccion.IntManSerie,
                            transaccion.IntManSerie1,
                            transaccion.IntManSerie2,
                            transaccion.IntManSerie3,
                            transaccion.IntManDocRefD,
                            transaccion.IntActualizaIvaIncluido,
                            transaccion.IntBasesTerceroReferencia,
                            transaccion.IntIvaMonofasico,
                            transaccion.IntFormatoFecha,
                            transaccion.IntObservacionTercero,
                            transaccion.IntIvaIncluido,
                            transaccion.IntManImpuesto1,
                            transaccion.IntManImpuesto2,
                            transaccion.IntIva,
                            transaccion.IntFactura,
                            transaccion.IntDecimalesDet,
                            transaccion.IntDecimalesCartera,
                            transaccion.IntDecimalesTotales,
                            transaccion.IntPlazoDoc,
                            transaccion.IntUtilidad,
                            transaccion.IntActualizaConsecutivo,
                            transaccion.StrObservaciones,
                            transaccion.IntDescuento,
                            transaccion.IntCapPorDescuento,
                            transaccion.IntCapturaDescuento,
                            transaccion.IntOpControlReferencia,
                            transaccion.IntGratis,
                            transaccion.IntCampoProdDet,
                            transaccion.IntVlrBaseImpto,
                            transaccion.IntTalla,
                            transaccion.IntColor,
                            transaccion.IntLote,
                            transaccion.IntLotexVencimiento,
                            transaccion.StrValParametro1,
                            transaccion.StrValParametro2,
                            transaccion.StrValParametro3,
                            transaccion.StrValParametro4,
                            transaccion.IntEditableValor1,
                            transaccion.IntEditableValor2,
                            transaccion.IntEditableValor3,
                            transaccion.IntEditableValor4,
                            transaccion.IntSumValaTotal,
                            transaccion.IntAfectaCosto,
                            transaccion.IntManPresupuesto,
                            transaccion.IntImpPlastico,
                            transaccion.IntFecha1,
                            transaccion.IntFecha2,
                            transaccion.IntActPosVenta,
                            transaccion.IntVendedorPorCaja,
                            transaccion.IntIngresoTicket,
                            transaccion.IntBusquedaPosTactil,
                            transaccion.IntCargaDescripcion1,
                            transaccion.IntBaseImptoDet,
                            transaccion.IntManUbicacion,
                            transaccion.IntPeso,
                            transaccion.IntActivoFijo,

                            //CARTERA
                            transaccion.IntDefaultCartera,
                            transaccion.IntDescuentoFinProd,
                            transaccion.IntTipoReciboPago,
                            transaccion.IntCxC,
                            transaccion.IntCxP,
                            transaccion.IntCapCartera,
                            transaccion.IntCarteraOtroPeriodo,
                            transaccion.IntSoloNeto,
                            transaccion.IntPermitePago,
                            transaccion.IntCapturaTotal,
                            transaccion.IntTotalesManual,
                            transaccion.IntMuestraCantidad,
                            transaccion.IntCantidadUno,
                            transaccion.IntCantidadMinima,
                            transaccion.IntFletes,
                            transaccion.IntFleteNoBases,
                            transaccion.IntFleteXCiudad,
                            transaccion.IntListaPreciosMinimo,
                            transaccion.IntMoneda,
                            transaccion.IntCargarF8,
                            transaccion.IntAjuste,
                            transaccion.IntDescuentoFin,
                            transaccion.IntDescuentoAplicacion,
                            transaccion.IntDescuentoPrioridad1,
                            transaccion.IntDescuentoPrioridad2,
                            transaccion.IntDescuentoPrioridad3,
                            transaccion.IntManCuotas,
                            transaccion.IntIntervaloCuotas,
                            transaccion.IntCapPorIntereses,
                            transaccion.IntManInteres,
                            transaccion.IntValidaPrecio1,
                            transaccion.IntValidacionPrMin,
                            transaccion.IntValidaPrecioMaximo,
                            transaccion.IntListaPreciosMaximo,
                            transaccion.IntImportar,
                            transaccion.IntCostoAlImportar,
                            transaccion.IntAjusteValor,
                            transaccion.IntPlazoDesFinanciero,
                            transaccion.IntValidaPorDescuento,
                            transaccion.IntDescMaxPrioridad1,
                            transaccion.IntDescMaxPrioridad2,
                            transaccion.IntDescMaxPrioridad3,
                            transaccion.IntDescMaxPrioridad4,
                            transaccion.IntControlDiasCartera,
                            transaccion.IntDiasBloqueoCartera,
                            transaccion.IntDiasXDependencia,

                            //INVENTARIOS
                            transaccion.IntTipoTransaccion,
                            transaccion.IntTipoCosteo,
                            transaccion.IntControlExistencias,
                            transaccion.IntPermiteAjuste,
                            transaccion.IntMensajeMin,
                            transaccion.IntMensajeMAx,
                            transaccion.IntManMenudeo,
                            transaccion.IntValidaCantidad,
                            transaccion.IntUndMedida,
                            transaccion.IntCambiaVrUnitario,
                            transaccion.IntRegrabaDoc,
                            transaccion.IntPromocionxCantidad,
                            transaccion.IntManEnsamble,
                            transaccion.IntMuestraCosto,
                            transaccion.IntCapturaCosto,
                            transaccion.IntIvaenCosto,
                            transaccion.IntImpuesto1Costo,
                            transaccion.IntImpuesto2Costo,
                            transaccion.IntCostoAgregado,
                            transaccion.IntCostoAValidar,
                            transaccion.IntTotalCantidadXFactor,
                            transaccion.IntValidaCantidadFactor,
                            transaccion.IntValidaCosto,
                            transaccion.IntTrEnsamble,
                            transaccion.IntTipoEnsamble,
                            transaccion.IntIncluyeProductoEnsamble,
                            transaccion.IntEnsamblexBodega,
                            transaccion.StrBodegaDDef,
                            transaccion.IntManFactor,
                            transaccion.IntCalculoFactor,
                            transaccion.StrFactorTexto,
                            transaccion.IntNoCantidadFactor,
                            transaccion.IntAsignaFactor,
                            transaccion.IntCantidadxFactor,

                            //PEDIDOS
                            transaccion.IntPedido,
                            transaccion.IntTipoPedido,
                            transaccion.IntGestionPedidos,
                            transaccion.IntGenDocumento,
                            transaccion.IntBodegaAux,
                            transaccion.IntDocumentoAuxTerceroAux,
                            transaccion.IntGenDocumentoCar,
                            transaccion.IntTransaccionGenDocumento,
                            transaccion.IntPorcentajeGen,
                            transaccion.IntTransaccionPedido,
                            transaccion.IntTipoComprobante,
                            transaccion.IntManejaPuntos,
                            transaccion.DatVencePuntos,
                            transaccion.IntAccionGestionPedido,
                            transaccion.StrMonedaDocAux,

                            //PRODUCCION
                            transaccion.IntProductoProduccion,
                            transaccion.IntCantidadProduccion,
                            transaccion.IntBtnTerminar,
                            transaccion.IntCostoXEtapas,
                            transaccion.IntVrUnitarioProduccion,

                            //DIAN
                            transaccion.IntControlRangos,
                            transaccion.IntManejaAnexos,
                            transaccion.IntEmailDependencia,
                            transaccion.IntMandatario,
                            transaccion.IntAgrupaDetalle,
                            transaccion.IntDocRefDian,
                            transaccion.InDespatchReference,
                            transaccion.IntReceiptDocument,
                            transaccion.IntAdditionalReference,
                            transaccion.IntFechaAdditionalReference,
                            transaccion.StrNumResolucion,
                            transaccion.StrPrefijo,
                            transaccion.DatFechaIniResol,
                            transaccion.DatFechaResol,
                            transaccion.DatFechaAprob,
                            transaccion.IntDocI,
                            transaccion.IntDocF,
                            transaccion.StrClaveTecnicaDIAN,
                            transaccion.IntAvisoRango,
                            transaccion.IntAvisoRangoDias,
                            transaccion.StrResolucion,
                            transaccion.IntEstadoFacturaE,
                            transaccion.StrIdSetDian,
                            transaccion.IntOpcionEnvioDianPos,
                            transaccion.IntValorPagoPasarela,
                            transaccion.IntExtensionDIAN,
                            transaccion.IntFormaPagoDian,
                            transaccion.IntAlertaAnexos,
                            transaccion.StrCodPrestadorSalud,
                            //PARAMETROS
                            transaccion.IntManReferencia1,
                            transaccion.StrTextoReferencia1,
                            transaccion.IntManReferencia2,
                            transaccion.StrTextoReferencia2,
                            transaccion.IntManReferencia3,
                            transaccion.StrTextoReferencia3,
                            transaccion.IntReferenciaDatosLote,
                            transaccion.IntValParametro1,
                            transaccion.IntValParametro2,
                            transaccion.IntValParametro3,
                            transaccion.IntValParametro4,
                            transaccion.IntFechas,
                            transaccion.StrFecha1,
                            transaccion.StrFecha2,
                            transaccion.StrFecha3,
                            transaccion.StrFecha4,
                            transaccion.IntAlfaRef1,
                            transaccion.IntAlfaRef2,
                            transaccion.IntAlfaRef3,
                            transaccion.IntMuestraTexto1,
                            transaccion.IntDependenciaTerceroAux,
                            transaccion.IntTerceroRfcia,
                            transaccion.StrTipoTerceroRef,
                            transaccion.StrNombreTerceroRef,
                            transaccion.StrCampania,
                            transaccion.IntSmartPdfAdjunto,
                            transaccion.IntAplicaValParametro1,
                            transaccion.IntAplicaValParametro2,
                            transaccion.IntAplicaValParametro3,
                            transaccion.IntAplicaValParametro4,
                            transaccion.IntPorValParametro1,
                            transaccion.IntPorValParametro2,
                            transaccion.IntPorValParametro3,
                            transaccion.IntPorValParametro4,
                            transaccion.IntPorOrigen1,
                            transaccion.IntPorMaximo,

                            //PAGOS
                            transaccion.IntTipoPago,
                            transaccion.IntNit,
                            transaccion.IntTercero2Detalle,
                            transaccion.IntCuenta,
                            transaccion.IntBase,
                            transaccion.IntBeneficiario,
                            transaccion.IntDetalle,
                            transaccion.IntMuestraCxcYCxp,
                            transaccion.IntComision,
                            transaccion.IntBloqueaPagoNoTercero,
                            transaccion.IntMonedaPago,
                            transaccion.IntManCartera,
                            transaccion.IntEdadxFechaPago,
                            transaccion.IntGestionPagos,
                            transaccion.IntAccion,
                            transaccion.IntRevCartera,
                            transaccion.IntOrigenConceptoPago,
                            transaccion.IntDocRefF9,
                            transaccion.StrPagoAbr,
                            transaccion.IntFormaPagoCap,
                            transaccion.StrConceptoPago,
                            transaccion.StrTipoCarteraDiferencia,
                            transaccion.IntTipoReciboAux,

                            //IMPUESTOS
                            TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
                            {
                                //string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
                                regimen.IdSeguridad,
                                regimen.IntEmpresa,
                                regimen.IntTransaccion,
                                regimen.IntTerceroReg,
                                regimen.IntTerceroResp05,
                                regimen.IntTerceroResp07,
                                regimen.IntTerceroResp09,
                                regimen.IntTerceroGranC,
                                regimen.IntTerceroAutoR,
                                regimen.IntIva,
                                IntRetIva = regimen.IntRetIva,
                                regimen.BolRetFuente,
                                regimen.BolRetCree,
                                IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
                                regimen.IntRetIca,
                                regimen.IntRestaRetFte,
                                regimen.IntRestaRetIva,
                                regimen.IntRestaRetIca,
                                regimen.IntPersonaReg,
                            }),
                            //DEFECTO
                            transaccion.StrTerceroDef,
                            transaccion.StrTerceroAuxDef,
                            transaccion.StrClaseDef,
                            transaccion.StrFPAnticiposDef,
                            transaccion.StrBodegaDef,
                            transaccion.StrCCostoDef,
                            transaccion.StrSubCCostoDef,
                            transaccion.StrSucursalesDef,
                            transaccion.StrTransaccionDef,
                            transaccion.StrFormaDePagoDef,
                            transaccion.StrConceptoDocAdicionalDef,

                            //MOVIL
                            transaccion.StrTextoFormatoMovil,
                            transaccion.IntPosicionTextoFormatoMovil,

                            //
                            transaccion.IntBaseReteFteXTercero,
                            transaccion.IntBaseReteIvaXTercero,
                            transaccion.IntBaseReteCreeAIU,

                            //CAMPOS FORMATO
                            transaccion.StrNombreComercialAdd,
                            transaccion.StrDireccionAdd,
                            transaccion.StrTelefonoAdd,
                            transaccion.StrCorreoAdd,
                            transaccion.StrCiudadAdd,
                            transaccion.StrDetalleAddFE1,
                            transaccion.StrDetalleAddFE2,
                            transaccion.StrDetalleAddFE3,
                            transaccion.StrDetalleAddFE4,
                            transaccion.StrDetalleAddFE5,

                        }
                    };
                }

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        // DELETE: api/TransaccionesApi
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Transacciones/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_transaccion)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

                TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

                transaccion = _transaccion.Eliminar(transaccion);

                object resultado = null;

                //Generamos respuesta de la petición
                if (transaccion != null)
                {
                    resultado = new
                    {

                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,
                        Datos = new
                        {
                            //GENERAL
                            transaccion.IntEmpresa,
                            transaccion.IntIdTransaccion,
                            transaccion.StrDescripcion,
                            transaccion.IntCausacion,
                            transaccion.IntPuntoVenta,
                            transaccion.IntPagoF3,
                            transaccion.IntCuadre,
                            transaccion.IntOperacionDoc,
                            transaccion.IntTipoDocumentoElectronico,
                            transaccion.IntEstado,
                            transaccion.IntFormatoFactura,
                            transaccion.IntFormatoPlataformaFE,
                            transaccion.IntManConsecutivo,
                            transaccion.IntContFecha,
                            transaccion.IntBloqueoFecha,
                            transaccion.IntControlPeriodo,
                            transaccion.IntValidaDocRef,
                            transaccion.IntControlFechaLote,
                            transaccion.IntCreaEncabezadoDoc,
                            transaccion.IntOpcionImpresion,
                            transaccion.IntControlCambios,
                            transaccion.IntVisible,
                            transaccion.IntImprimeCant0,
                            transaccion.IntEmailAuto,
                            transaccion.IntImpresionLote,
                            transaccion.IntResumen,
                            transaccion.IntPermitePedidoCero,
                            transaccion.IntNoPermite0,
                            transaccion.IntValidaEstado,
                            transaccion.IntPrecioUnitario,
                            transaccion.IntOrigenPrecioUnitario,

                            //DOCUMENTOS
                            transaccion.IntManSucursal,
                            transaccion.IntManCCosto,
                            transaccion.IntManSubCCosto,
                            transaccion.IntManClase,
                            transaccion.IntVendedor,
                            transaccion.IntVendedorUsuario,
                            transaccion.IntVinculado,
                            transaccion.IntImagenes,
                            transaccion.IntCasos,
                            transaccion.IntEditAlertaCasos,
                            transaccion.IntLocalEnc,
                            transaccion.IntManReferencia,
                            transaccion.IntDctoRef,
                            transaccion.IntManMoneda,
                            transaccion.IntParametro1,
                            transaccion.IntPagos,
                            transaccion.IntForPagoDIAN,
                            transaccion.IntConceptoDocAdicional,
                            transaccion.IntBodega,
                            transaccion.IntBodegaDestino,
                            transaccion.IntTipoEvento,
                            transaccion.IntSucursalDet,
                            transaccion.IntCCostoDet,
                            transaccion.IntSubCCostoDet,
                            transaccion.IntVendedorDet,
                            transaccion.IntTerceroDet,
                            transaccion.IntVinculadoDet,
                            transaccion.IntMuestraExistencias,
                            transaccion.IntBodegaDet,
                            transaccion.IntIncrementaSerie,
                            transaccion.IntManSerie,
                            transaccion.IntManSerie1,
                            transaccion.IntManSerie2,
                            transaccion.IntManSerie3,
                            transaccion.IntManDocRefD,
                            transaccion.IntActualizaIvaIncluido,
                            transaccion.IntBasesTerceroReferencia,
                            transaccion.IntIvaMonofasico,
                            transaccion.IntFormatoFecha,
                            transaccion.IntObservacionTercero,
                            transaccion.IntIvaIncluido,
                            transaccion.IntManImpuesto1,
                            transaccion.IntManImpuesto2,
                            transaccion.IntIva,
                            transaccion.IntFactura,
                            transaccion.IntDecimalesDet,
                            transaccion.IntDecimalesCartera,
                            transaccion.IntDecimalesTotales,
                            transaccion.IntPlazoDoc,
                            transaccion.IntUtilidad,
                            transaccion.IntActualizaConsecutivo,
                            transaccion.StrObservaciones,
                            transaccion.IntDescuento,
                            transaccion.IntCapPorDescuento,
                            transaccion.IntCapturaDescuento,
                            transaccion.IntOpControlReferencia,
                            transaccion.IntGratis,
                            transaccion.IntCampoProdDet,
                            transaccion.IntVlrBaseImpto,
                            transaccion.IntTalla,
                            transaccion.IntColor,
                            transaccion.IntLote,
                            transaccion.IntLotexVencimiento,
                            transaccion.StrValParametro1,
                            transaccion.StrValParametro2,
                            transaccion.StrValParametro3,
                            transaccion.StrValParametro4,
                            transaccion.IntEditableValor1,
                            transaccion.IntEditableValor2,
                            transaccion.IntEditableValor3,
                            transaccion.IntEditableValor4,
                            transaccion.IntSumValaTotal,
                            transaccion.IntAfectaCosto,
                            transaccion.IntManPresupuesto,
                            transaccion.IntImpPlastico,
                            transaccion.IntFecha1,
                            transaccion.IntFecha2,
                            transaccion.IntActPosVenta,
                            transaccion.IntVendedorPorCaja,
                            transaccion.IntIngresoTicket,
                            transaccion.IntBusquedaPosTactil,
                            transaccion.IntCargaDescripcion1,
                            transaccion.IntBaseImptoDet,
                            transaccion.IntManUbicacion,
                            transaccion.IntPeso,
                            transaccion.IntActivoFijo,

                            //CARTERA
                            transaccion.IntDefaultCartera,
                            transaccion.IntDescuentoFinProd,
                            transaccion.IntTipoReciboPago,
                            transaccion.IntCxC,
                            transaccion.IntCxP,
                            transaccion.IntCapCartera,
                            transaccion.IntCarteraOtroPeriodo,
                            transaccion.IntSoloNeto,
                            transaccion.IntPermitePago,
                            transaccion.IntCapturaTotal,
                            transaccion.IntTotalesManual,
                            transaccion.IntMuestraCantidad,
                            transaccion.IntCantidadUno,
                            transaccion.IntCantidadMinima,
                            transaccion.IntFletes,
                            transaccion.IntFleteNoBases,
                            transaccion.IntFleteXCiudad,
                            transaccion.IntListaPreciosMinimo,
                            transaccion.IntMoneda,
                            transaccion.IntCargarF8,
                            transaccion.IntAjuste,
                            transaccion.IntDescuentoFin,
                            transaccion.IntDescuentoAplicacion,
                            transaccion.IntDescuentoPrioridad1,
                            transaccion.IntDescuentoPrioridad2,
                            transaccion.IntDescuentoPrioridad3,
                            transaccion.IntManCuotas,
                            transaccion.IntIntervaloCuotas,
                            transaccion.IntCapPorIntereses,
                            transaccion.IntManInteres,
                            transaccion.IntValidaPrecio1,
                            transaccion.IntValidacionPrMin,
                            transaccion.IntValidaPrecioMaximo,
                            transaccion.IntListaPreciosMaximo,
                            transaccion.IntImportar,
                            transaccion.IntCostoAlImportar,
                            transaccion.IntAjusteValor,
                            transaccion.IntPlazoDesFinanciero,
                            transaccion.IntValidaPorDescuento,
                            transaccion.IntDescMaxPrioridad1,
                            transaccion.IntDescMaxPrioridad2,
                            transaccion.IntDescMaxPrioridad3,
                            transaccion.IntDescMaxPrioridad4,
                            transaccion.IntControlDiasCartera,
                            transaccion.IntDiasBloqueoCartera,
                            transaccion.IntDiasXDependencia,

                            //INVENTARIOS
                            transaccion.IntTipoTransaccion,
                            transaccion.IntTipoCosteo,
                            transaccion.IntControlExistencias,
                            transaccion.IntPermiteAjuste,
                            transaccion.IntMensajeMin,
                            transaccion.IntMensajeMAx,
                            transaccion.IntManMenudeo,
                            transaccion.IntValidaCantidad,
                            transaccion.IntUndMedida,
                            transaccion.IntCambiaVrUnitario,
                            transaccion.IntRegrabaDoc,
                            transaccion.IntPromocionxCantidad,
                            transaccion.IntManEnsamble,
                            transaccion.IntMuestraCosto,
                            transaccion.IntCapturaCosto,
                            transaccion.IntIvaenCosto,
                            transaccion.IntImpuesto1Costo,
                            transaccion.IntImpuesto2Costo,
                            transaccion.IntCostoAgregado,
                            transaccion.IntCostoAValidar,
                            transaccion.IntTotalCantidadXFactor,
                            transaccion.IntValidaCantidadFactor,
                            transaccion.IntValidaCosto,
                            transaccion.IntTrEnsamble,
                            transaccion.IntTipoEnsamble,
                            transaccion.IntIncluyeProductoEnsamble,
                            transaccion.IntEnsamblexBodega,
                            transaccion.StrBodegaDDef,
                            transaccion.IntManFactor,
                            transaccion.IntCalculoFactor,
                            transaccion.StrFactorTexto,
                            transaccion.IntNoCantidadFactor,
                            transaccion.IntAsignaFactor,
                            transaccion.IntCantidadxFactor,

                            //PEDIDOS
                            transaccion.IntPedido,
                            transaccion.IntTipoPedido,
                            transaccion.IntGestionPedidos,
                            transaccion.IntGenDocumento,
                            transaccion.IntBodegaAux,
                            transaccion.IntDocumentoAuxTerceroAux,
                            transaccion.IntGenDocumentoCar,
                            transaccion.IntTransaccionGenDocumento,
                            transaccion.IntPorcentajeGen,
                            transaccion.IntTransaccionPedido,
                            transaccion.IntTipoComprobante,
                            transaccion.IntManejaPuntos,
                            transaccion.DatVencePuntos,
                            transaccion.IntAccionGestionPedido,
                            transaccion.StrMonedaDocAux,

                            //PRODUCCION
                            transaccion.IntProductoProduccion,
                            transaccion.IntCantidadProduccion,
                            transaccion.IntBtnTerminar,
                            transaccion.IntCostoXEtapas,
                            transaccion.IntVrUnitarioProduccion,

                            //DIAN
                            transaccion.IntControlRangos,
                            transaccion.IntManejaAnexos,
                            transaccion.IntEmailDependencia,
                            transaccion.IntMandatario,
                            transaccion.IntAgrupaDetalle,
                            transaccion.IntDocRefDian,
                            transaccion.InDespatchReference,
                            transaccion.IntReceiptDocument,
                            transaccion.IntAdditionalReference,
                            transaccion.IntFechaAdditionalReference,
                            transaccion.StrNumResolucion,
                            transaccion.StrPrefijo,
                            transaccion.DatFechaIniResol,
                            transaccion.DatFechaResol,
                            transaccion.DatFechaAprob,
                            transaccion.IntDocI,
                            transaccion.IntDocF,
                            transaccion.StrClaveTecnicaDIAN,
                            transaccion.IntAvisoRango,
                            transaccion.IntAvisoRangoDias,
                            transaccion.StrResolucion,
                            transaccion.IntEstadoFacturaE,
                            transaccion.StrIdSetDian,
                            transaccion.IntOpcionEnvioDianPos,
                            transaccion.IntValorPagoPasarela,
                            transaccion.IntExtensionDIAN,
                            transaccion.IntFormaPagoDian,
                            transaccion.IntAlertaAnexos,
                            transaccion.StrCodPrestadorSalud,
                            //PARAMETROS
                            transaccion.IntManReferencia1,
                            transaccion.StrTextoReferencia1,
                            transaccion.IntManReferencia2,
                            transaccion.StrTextoReferencia2,
                            transaccion.IntManReferencia3,
                            transaccion.StrTextoReferencia3,
                            transaccion.IntReferenciaDatosLote,
                            transaccion.IntValParametro1,
                            transaccion.IntValParametro2,
                            transaccion.IntValParametro3,
                            transaccion.IntValParametro4,
                            transaccion.IntFechas,
                            transaccion.StrFecha1,
                            transaccion.StrFecha2,
                            transaccion.StrFecha3,
                            transaccion.StrFecha4,
                            transaccion.IntAlfaRef1,
                            transaccion.IntAlfaRef2,
                            transaccion.IntAlfaRef3,
                            transaccion.IntMuestraTexto1,
                            transaccion.IntDependenciaTerceroAux,
                            transaccion.IntTerceroRfcia,
                            transaccion.StrTipoTerceroRef,
                            transaccion.StrNombreTerceroRef,
                            transaccion.StrCampania,
                            transaccion.IntSmartPdfAdjunto,
                            transaccion.IntAplicaValParametro1,
                            transaccion.IntAplicaValParametro2,
                            transaccion.IntAplicaValParametro3,
                            transaccion.IntAplicaValParametro4,
                            transaccion.IntPorValParametro1,
                            transaccion.IntPorValParametro2,
                            transaccion.IntPorValParametro3,
                            transaccion.IntPorValParametro4,
                            transaccion.IntPorOrigen1,
                            transaccion.IntPorMaximo,

                            //PAGOS
                            transaccion.IntTipoPago,
                            transaccion.IntNit,
                            transaccion.IntTercero2Detalle,
                            transaccion.IntCuenta,
                            transaccion.IntBase,
                            transaccion.IntBeneficiario,
                            transaccion.IntDetalle,
                            transaccion.IntMuestraCxcYCxp,
                            transaccion.IntComision,
                            transaccion.IntBloqueaPagoNoTercero,
                            transaccion.IntMonedaPago,
                            transaccion.IntManCartera,
                            //transaccion.IntParametro1,
                            transaccion.IntEdadxFechaPago,
                            transaccion.IntGestionPagos,
                            transaccion.IntAccion,
                            transaccion.IntRevCartera,
                            transaccion.IntOrigenConceptoPago,
                            transaccion.IntDocRefF9,
                            transaccion.StrPagoAbr,
                            transaccion.IntFormaPagoCap,
                            transaccion.StrConceptoPago,
                            transaccion.StrTipoCarteraDiferencia,
                            transaccion.IntTipoReciboAux,

                            //IMPUESTOS
                            TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
                            {
                                //IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
                                regimen.IdSeguridad,
                                regimen.IntEmpresa,
                                regimen.IntTransaccion,
                                regimen.IntTerceroReg,
                                regimen.IntTerceroResp05,
                                regimen.IntTerceroResp07,
                                regimen.IntTerceroResp09,
                                regimen.IntTerceroGranC,
                                regimen.IntTerceroAutoR,
                                regimen.IntIva,
                                IntRetIva = regimen.IntRetIva,
                                regimen.BolRetFuente,
                                regimen.BolRetCree,
                                IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
                                regimen.IntRetIca,
                                regimen.IntRestaRetFte,
                                regimen.IntRestaRetIva,
                                regimen.IntRestaRetIca,
                                regimen.IntPersonaReg,
                            }),

                            //DEFECTO
                            transaccion.StrTerceroDef,
                            transaccion.StrTerceroAuxDef,
                            transaccion.StrClaseDef,
                            transaccion.StrFPAnticiposDef,
                            transaccion.StrBodegaDef,
                            transaccion.StrCCostoDef,
                            transaccion.StrSubCCostoDef,
                            transaccion.StrSucursalesDef,
                            transaccion.StrTransaccionDef,
                            transaccion.StrFormaDePagoDef,
                            transaccion.StrConceptoDocAdicionalDef,

                            //MOVIL
                            transaccion.StrTextoFormatoMovil,
                            transaccion.IntPosicionTextoFormatoMovil,

                            //
                            transaccion.IntBaseReteFteXTercero,
                            transaccion.IntBaseReteIvaXTercero,
                            transaccion.IntBaseReteCreeAIU,

                            //CAMPOS FORMATO
                            transaccion.StrNombreComercialAdd,
                            transaccion.StrDireccionAdd,
                            transaccion.StrTelefonoAdd,
                            transaccion.StrCorreoAdd,
                            transaccion.StrCiudadAdd,
                            transaccion.StrDetalleAddFE1,
                            transaccion.StrDetalleAddFE2,
                            transaccion.StrDetalleAddFE3,
                            transaccion.StrDetalleAddFE4,
                            transaccion.StrDetalleAddFE5,
                        }
                    };
                }

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Transacciones/Obtener")]
        public HttpResponseMessage Obtener(string codigo_empresa, string codigo_transaccion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El Código de la Transacción es obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_empresa))
                    throw new Exception("El Código de la Empresa es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
                List<TblTransacciones> datos = _transaccion.Consultar(codigo_empresa, codigo_transaccion);

                Transaccion transaccion_new = new Transaccion();
                List<HGIData.HGIServiciosWeb.Transaccion> resultado = (from item in datos select transaccion_new.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Transacciones/ObtenerLista")]
        public HttpResponseMessage ObtenerListaWS(string codigo_transaccion, string tipo_transaccion, string codigo_usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_transaccion))
                    throw new Exception("El código de la Transacción es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_transaccion))
                    throw new Exception("El Tipo de Transacción es obligatorio.");

                if (string.IsNullOrWhiteSpace(tipo_transaccion))
                    throw new Exception("El Código de Usuario es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Transacciones _transaccion = new Ctrl_Transacciones(auth);
                List<HGIData.HGIServiciosWeb.Objetos.Configuracion.TransaccionLista> resultado = _transaccion.ConsultarLista(codigo_transaccion, tipo_transaccion, codigo_usuario);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Transacciones/ObtenerPorUsuario")]
        public HttpResponseMessage ObtenerPorUsuario(string codigo_usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OpcionesExtrasPorUsuario ctrl_OpcionesExtrasPorUsuario = new Ctrl_OpcionesExtrasPorUsuario(auth);
                List<TransaccionOpcionExtra> informe = ctrl_OpcionesExtrasPorUsuario.ObtenerPorUsuario(codigo_usuario, auth.App_Parametros.UsuarioCodigoEmpresa.ToString());

                return Request.CreateResponse(HttpStatusCode.OK, informe);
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