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
    public class MovimientoBancarioApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

        #region Consultar
        // GET: api/MovimientoBancario
        [JwtAuthentication]
        [HttpGet]
        [Route("api/MovimientoBancario/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

                List<TblForPagos> MovimientoBancario = _MovimientoBancario.Consultar();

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
        [Route("api/MovimientoBancario/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

                TblForPagos MovimientoBancario = _MovimientoBancario.Consultar(codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(MovimientoBancario)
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
        [Route("api/MovimientoBancario/Insertar")]
        public HttpResponseMessage Insertar(TblForPagos TblForPagos)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_MovimientoBancario _MovimientoBancario = new Ctrl_MovimientoBancario(auth);

                //Guardamos registro
                TblForPagos TblForPago = _MovimientoBancario.Insertar(TblForPagos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(TblForPago)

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
        [Route("api/MovimientoBancario/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo, TblForPagos TblForPago )
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_MovimientoBancario _TblForPagos = new Ctrl_MovimientoBancario(auth);

                TblForPagos TblForPagos = _TblForPagos.Consultar(codigo);

                TblForPagos = _TblForPagos.Eliminar(TblForPagos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = Convertir(TblForPagos)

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
        private static object Convertir(TblForPagos d)
        {

            object resultado = new
            {
                d.IntTipoRecibo,
                d.IntRecibo,
                d.IntRegistro,
                d.IntForPago,
                d.StrBanco,
                d.StrDocumento,
                d.IntValor,
                d.IntSaldo,
                d.IntConciliado,
                d.IntNaturaleza,
                d.StrCaja,
                d.IntTurno

            };
            return resultado;
        }
        #endregion



    }
}
