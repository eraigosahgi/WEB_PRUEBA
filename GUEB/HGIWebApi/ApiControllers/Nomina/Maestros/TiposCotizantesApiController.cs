using HGICtrlNomina.Maestros;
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

namespace HGIWebApi.ApiControllers.Nomina.Maestros
{
    public class TiposCotizantesApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Empleados;

        #region Consultar
        // GET: api/TipoCotizante
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TiposCotizantes/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_TiposCotizantes _TipoCotizante = new Ctrl_TiposCotizantes(auth);

                List<TblTiposCotizantes> TipoCotizante = _TipoCotizante.Consultar();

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
                        Datos = TipoCotizante.Select(TiposCotizantes => new
                        {
                            TiposCotizantes.IdSeguridad,
                            TiposCotizantes.StrIdTipo,
                            TiposCotizantes.StrDescripcion


                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = TipoCotizante.Select(d => new
                    {
                        Codigo = d.StrIdTipo.ToString(),
                        Descripcion = d.StrDescripcion.ToString(),

                    });

                }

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

        #region ConsultarPorCodigo
        // GET: api/TipoCotizanteApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TiposCotizantes/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_TipoCotizante)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_TiposCotizantes _TiposCotizantes = new Ctrl_TiposCotizantes(auth);

                TblTiposCotizantes TiposCotizantes = _TiposCotizantes.ConsultarCodigo(codigo_TipoCotizante);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TiposCotizantes.IdSeguridad,
                        TiposCotizantes.StrIdTipo,
                        TiposCotizantes.StrDescripcion,

                    }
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
            #endregion

        }
        #endregion

    }
}
