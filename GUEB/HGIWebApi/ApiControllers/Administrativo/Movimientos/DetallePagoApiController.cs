using HGICtrlAdministrativo.Movimientos;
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
    public class DetallePagoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        #region Consultar
        // GET: api/DetallePago
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DetallePago/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_DetallePago _detallePago = new Ctrl_DetallePago(auth);

                List<TblDetallePagos> detallePago = _detallePago.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,

                    };
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK);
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


        // GET: api/LineaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/DetallePago/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_DetallePago _detallePago = new Ctrl_DetallePago(auth);

                TblDetallePagos detallePago = _detallePago.Consultar(codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(detallePago)
                };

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

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/DetallePago/Insertar")]
        public HttpResponseMessage Insertar(TblDetallePagos TblFestivo)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_DetallePago _DetallePago = new Ctrl_DetallePago(auth);

                //Guardamos registro
                TblDetallePagos TblDetallePagos = _DetallePago.Insertar(TblFestivo);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(TblDetallePagos)

                };
                //Respuesta correcta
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
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/DetallePago/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo, TblDetallePagos TblDetallePagos)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_DetallePago _TblDetallePago = new Ctrl_DetallePago(auth);

                TblDetallePagos TblDetallePago = _TblDetallePago.Consultar(codigo);

                TblDetallePago = _TblDetallePago.Eliminar(TblDetallePagos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(TblDetallePagos)

                };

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
        #endregion

        #region Convertir
        private static object Convertir(TblDetallePagos d)
        {

            object resultado = new
            {
                d.IntTipoRecibo,
                d.IntRecibo,
                d.IntRegistro,
                d.IntTransaccion,
                d.IntDocumento,
                d.IntCuota,
                d.StrConcepto,
                d.StrGrupo,
                d.StrTipoCartera,
                d.IntPago,
                d.IntGrupo,
                d.IntDocRef,
                d.StrTercero,
                d.StrTercero2,
                d.IntNaturaleza,
                d.StrCuentaNIIF,
                d.StrCuentaPCGA,
                d.IntBase,
                d.IntBase2,
                d.StrSucursal,
                d.StrCCosto,
                d.StrSubCCosto,
                d.StrDetalle
            };
            return resultado;
        }
        #endregion

    }
}
