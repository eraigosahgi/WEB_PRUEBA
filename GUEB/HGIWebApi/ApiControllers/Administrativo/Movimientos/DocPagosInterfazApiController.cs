using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocPagosInterfazApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosDocumentos;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.DocumentosPagos; //Permiso administrativo
                    break;
            }
        }

        // GET: api/DocumentosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DocPagosInterfaz/ConsultaInterfaz")]
        public HttpResponseMessage ConsultaInterfaz(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, bool incluye_sincronizado)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos(auth);

                List<TblDocPagos> documentos = _documento.ConsultarContabilizar(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, incluye_sincronizado);

                object resultado;
                //Resultado de validación con permisos
                resultado = documentos.Select(d => new
                {
                    Contabilizar = true,
                    d.IdSeguridad,
                    d.IntEmpresa,
                    d.IntTipoRecibo,
                    IntDocumento = d.IntRecibo.ToString(),
                    d.IntAno,
                    d.IntPeriodo,
                    d.DatFecha,
                    d.StrTercero,
                    strNombre = d.TblTerceros.StrNombre,
                    d.StrObservaciones,
                    d.IntPago,
                    d.IntDiferencia,
                    detalles = d.TblDetallePagos.Select(det => new
                    {
                        det.IntEmpresa,
                        det.IntTipoRecibo,
                        det.IntRecibo,
                        det.IntRegistro,
                        det.IntTransaccion,
                        det.IntDocumento,
                        det.IntCuota,
                        det.StrConcepto,
                        desc_concepto = (det.TblConceptosPago == null) ? "" : det.TblConceptosPago.StrDescripcion,
                        det.StrGrupo,
                        det.IntPago,
                        det.StrTercero,
                        det.IntNaturaleza,
                        det.StrCuentaPCGA,
                        det.StrCuentaNIIF,
                        det.StrSucursal,
                        det.StrCCosto,
                        det.StrSubCCosto,
                        det.StrDetalle,
                        det.IntBase,
                        det.IntBase2,
                        det.IntDocRef,
                        det.IdSeguridad,
                        det.StrTipoCartera,
                        det.IntGrupo,
                    }),
                    pagos = d.TblForPagos.Select(pag => new
                    {
                        pag.IntEmpresa,
                        pag.IntTipoRecibo,
                        pag.IntRecibo,
                        pag.IntRegistro,
                        pag.StrDocumento,
                        pag.IntForPago,
                        desc_ForPago = pag.TblFormasdePago.StrDescripcion,
                        pag.StrBanco,
                        CuentaPCGA = pag.TblBancos.StrCuentaPCGA,
                        CuentaNIIF = pag.TblBancos.StrCuentaNIIF,
                        pag.IntNaturaleza,
                        pag.IntValor,
                        pag.IntSaldo,
                        pag.IdSeguridad,
                        StrTercero = pag.TblBancos.StrTercero,
                        StrCCosto = pag.TblBancos.StrCCosto
                    }),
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


        //[JwtAuthentication]
        //[HttpPost]
        //[Route("api/DocPagosInterfaz/ActualizarContabilizados")]
        //public HttpResponseMessage ActualizarContabilizados(List<Guid> lista_de_documentos)
        //{
        //	try
        //	{
        //		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

        //		HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_DocPagos(auth);

        //		List<Guid> lista_de_guid = _documento.ActualizarContabilizados(lista_de_documentos);

        //		return Request.CreateResponse(HttpStatusCode.OK, lista_de_guid);
        //	}
        //	catch (ExcepcionHgi e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
        //	}
        //	catch (Exception e)
        //	{
        //		//Aqui debemos colocar el objeto con el que se va a responder
        //		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
        //	}

        //}
    }
}