using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosInterfazApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Documentos;

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosInterfaz/ConsultaInterfaz")]
        public HttpResponseMessage ConsultaInterfaz(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos _docfe = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosElectronicos(auth);

                List<TblDocumentos> documentos = _documento.ConsultarContabilizar(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, incluye_sincronizado);

                object resultado;
                //Resultado de validación con permisos
                resultado = documentos.Select(d => new
                {
                    Contabilizar = true,
                    d.IdSeguridad,
                    d.IntEmpresa,
                    d.IntTransaccion,
                    IntDocumento = d.IntDocumento.ToString(),
                    d.IntAno,
                    d.IntPeriodo,
                    d.DatFecha,
                    d.StrTercero,
                    strNombre = d.TblTerceros.StrNombre,
                    d.StrTerceroAux,
                    d.IntBodega,
                    d.StrClase,
                    d.StrSucursal,
                    d.StrCCosto,
                    d.StrSubCCosto,
                    d.IntDocRef,
                    d.StrLocal,
                    d.IntValor,
                    d.IntSubtotal,
                    d.IntDDescuento,
                    d.IntIva,
                    d.IntVrImpuesto1,
                    d.IntFletes,
                    d.IntIntereses,
                    d.IntTotal,
                    d.IntRetFte,
                    d.IntRetCree,
                    d.IntRetIva,
                    d.IntRetIca,
                    d.IntNeto,
                    d.IntCostoAgregado,
                    d.IntCambio,
                    d.StrObservaciones,
                    d.IntInteres,
                    d.IntCartera,
                    d.IntValorPar1,
                    d.IntValorPar2,
                    d.IntValorPar3,
                    d.IntValorPar4,
                    Pdf = _docfe.ConsultarPdf(d.IdSeguridad),
                    detalles = d.TblDetalleDocumentos.Select(det => new
                    {
                        det.IntEmpresa,
                        det.IntTransaccion,
                        det.IntDocumento,
                        det.StrProducto,
                        det.IntValorTotal,
                        det.IntValorDescuento,
                        det.IntValorIva,
                        det.IntVrImpuesto1,
                        det.IntVrImpuesto2,
                        det.IntValorCosto,
                        det.IntCostoAgregado,
                        det.IntReteFte,
                        det.StrSucursal,
                        det.StrCCosto,
                        det.StrSubCCosto,
                        det.StrDescripcion1,
                        det.StrTercero,
                        det.IntGratis,
                        det.IntVlrBaseImpto,
                        det.IdSeguridad,
                        StrClase_det = det.TblProductos.StrClase,
                        IntIdIva = det.TblProductos.IntIva,
                        IntIdImpuesto1 = det.TblProductos.IntImpuesto1,
                        IntIdImpuesto2 = det.TblProductos.IntImpuesto2,
                        IntIdRetencion = det.TblProductos.IntRetencion,
                    }),
                    pagos = d.TblDocumentosPago.Select(pag => new
                    {
                        pag.IntEmpresa,
                        pag.IntTransaccion,
                        pag.IntDocumento,
                        pag.IntForPago,
                        pag.StrDocref,
                        pag.IntValor,
                        pag.IntValorUni,
                        pag.IdSeguridad,
                        pag.IdRegistro,
                        pag.IntCant,
                        pag.StrBanco,
                        pag.StrTransref,
                        IntDenominacion = pag.IntDenominacion == null ? 0 : pag.IntDenominacion,
                        pag.IntPuntos,
                        pag.StrObservaciones
                    }),
                });





                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }


        [JwtAuthentication]
        [HttpPost]
        [Route("api/DocumentosInterfaz/ActualizarContabilizados")]
        public HttpResponseMessage ActualizarContabilizados(List<Guid> lista_de_documentos)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                List<Guid> lista_de_guid = _documento.ActualizarContabilizados(lista_de_documentos);

                return Request.CreateResponse(HttpStatusCode.OK, lista_de_guid);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocumentosInterfaz/ConsultaGastoInterfaz")]
        public HttpResponseMessage ConsultaGastoInterfaz(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

                List<TblDocumentos> documentos = _documento.ConsultarCausacionesGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, string.Empty, incluye_sincronizado);

                object resultado;
                //Resultado de validación con permisos
                resultado = documentos.Select(d => new
                {
                    Contabilizar = true,
                    d.IdSeguridad,
                    d.IntEmpresa,
                    d.IntTransaccion,
                    IntDocumento = d.IntDocumento.ToString(),
                    d.IntAno,
                    d.IntPeriodo,
                    d.DatFecha,
                    d.StrTercero,
                    strNombre = d.TblTerceros.StrNombre,
                    StrCuentaPCGA = d.TblClases.StrCuentaPCGA,
                    StrCuentaNIIF = d.TblClases.StrCuentaNIIF,
                    d.StrClase,
                    d.StrSucursal,
                    d.StrCCosto,
                    d.StrSubCCosto,
                    d.IntDocRef,
                    d.IntValor,
                    d.IntSubtotal,
                    d.IntIva,
                    d.IntTotal,
                    d.IntRetFte,
                    d.IntRetCree,
                    d.IntRetIva,
                    d.IntRetIca,
                    d.IntNeto,
                    d.StrObservaciones,
                    //Pdf = _docfe.ConsultarPdf(d.IdSeguridad),
                    detalles = d.TblDetalleDocumentosGastos.Select(det => new
                    {
                        det.IntEmpresa,
                        det.IntTransaccion,
                        det.IntDocumento,
                        det.StrTercero,
                        strNombre = det.TblTerceros.StrNombre,
                        det.StrCuentaPCGA,
                        det.StrCuentaNIIF,
                        det.StrReferencia,
                        det.StrDetalle,
                        det.IntNaturaleza,
                        det.IntValor,
                        det.IntBase,
                        det.IntBase2,
                        det.IntRegistro,
                        det.IntVrIva,
                        det.IntTRet,
                        det.IntVrRet,
                        det.IntTRIva,
                        det.IntVrRIva,
                        det.StrActivo,
                        det.StrSucursal,
                        det.StrCcosto,
                        det.StrSubCcosto,
                        det.StrTercero2,
                        det.IdSeguridad,
                    })
                });

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

    }
}